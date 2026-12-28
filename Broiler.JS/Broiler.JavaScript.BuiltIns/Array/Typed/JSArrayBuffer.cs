using System;
using Broiler.JavaScript.ExpressionCompiler;
using Broiler.JavaScript.BuiltIns.Symbol;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Extensions;
using Broiler.JavaScript.Engine.Core;
using Broiler.ECMAScript.Numbers;
using Broiler.ECMAScript.Text;

namespace Broiler.JavaScript.BuiltIns.Array.Typed;

[JSClassGenerator("ArrayBuffer")]
public partial class JSArrayBuffer : JSObject, Function.IReadsNewTargetPrototype
{
    // What the constructor read, until [[Construct]] takes it.
    private protected JSValue newTargetPrototype;

    JSValue Function.IReadsNewTargetPrototype.TakeNewTargetPrototype()
    {
        var read = newTargetPrototype;
        newTargetPrototype = null;
        return read;
    }

    private static JSArrayBuffer RequireArrayBuffer(JSValue value, string methodName)
    {
        // The ArrayBuffer.prototype methods are not generic over a SharedArrayBuffer
        // (IsSharedArrayBuffer(O) is true → TypeError), even though both share this C#
        // base type.
        if (value is SharedArrayBuffer)
            throw JSEngine.NewTypeError($"ArrayBuffer.prototype.{methodName} is not generic for SharedArrayBuffer");

        if (value is JSArrayBuffer arrayBuffer)
            return arrayBuffer;

        throw JSEngine.NewTypeError($"ArrayBuffer.prototype.{methodName} called on incompatible receiver");
    }

    private static JSValue ToNumberPrimitive(JSValue value)
    {
        if (value is not JSObject @object)
            return value;

        var toPrimitive = @object[(IJSSymbol)JSSymbol.toPrimitive];
        if (!toPrimitive.IsUndefined && !toPrimitive.IsNull)
        {
            var primitive = toPrimitive.InvokeFunction(new Arguments(@object, JSConstants.Number));
            if (primitive.IsObject)
                throw JSEngine.NewTypeError("Cannot convert object to primitive value");

            return primitive;
        }

        if (@object[KeyStrings.valueOf] is IJSFunction valueOf)
        {
            var primitive = valueOf.InvokeFunction(new Arguments(@object));
            if (!primitive.IsObject)
                return primitive;
        }

        if (@object[KeyStrings.toString] is IJSFunction toString)
        {
            var primitive = toString.InvokeFunction(new Arguments(@object));
            if (!primitive.IsObject)
                return primitive;
        }

        throw JSEngine.NewTypeError("Cannot convert object to primitive value");
    }

    // ToIntegerOrInfinity (§7.1.5): this engine's ToNumber, then the shared library's operation, held
    // within int for the callers' clamps (SJL-4.5).
    internal static int IntegerOf(JSValue value, int defaultValue)
    {
        if (value == null || value.IsUndefined)
            return defaultValue;

        var integer = IntegerConversions.ToIntegerOrInfinity(ToNumberPrimitive(value).DoubleValue);
        return integer >= int.MaxValue ? int.MaxValue : integer <= int.MinValue ? int.MinValue : (int)integer;
    }

    internal static int ByteLengthOf(JSValue value, int defaultValue)
    {
        var n = LongByteLengthOf(value, defaultValue);
        // ByteLengthOf is used for callers that allocate immediately (resize, slice, …) where
        // exceeding the host's byte-array bound is a RangeError at the point of use; for the
        // ArrayBuffer / SharedArrayBuffer constructors this check must instead happen AFTER
        // OrdinaryCreateFromConstructor has fired NewTarget's prototype getter, so they call
        // LongByteLengthOf directly and gate the int.MaxValue check themselves.
        if (n > int.MaxValue)
            throw JSEngine.NewRangeError("ArrayBuffer allocation failed");
        return (int)n;
    }

    // ToIndex (ECMA-262 §7.1.22) — the shared library's range rule (SJL-4.5), which accepts up to
    // 2^53-1 and truncates a fraction in (-1, 0) to 0; the RangeError is this engine's. It returns a
    // long so the caller can defer the host-side byte-array bound (Array.MaxLength ≈ int.MaxValue) to
    // the actual CreateByteDataBlock step (test262 ArrayBuffer/data-allocation-after-object-creation).
    internal static long LongByteLengthOf(JSValue value, long defaultValue)
    {
        if (value == null || value.IsUndefined)
            return defaultValue;

        if (!IntegerConversions.TryToIndex(ToNumberPrimitive(value).DoubleValue, out var index))
            throw JSEngine.NewRangeError("Invalid ArrayBuffer length");

        return index;
    }

    private static JSValue GetSpeciesConstructor(JSArrayBuffer source)
    {
        var defaultConstructor = Intrinsics.Constructor(KeyStrings.ArrayBuffer);
        var constructor = source[KeyStrings.constructor];
        // SpeciesConstructor: only an undefined "constructor" falls back to the default; any other
        // non-object value (e.g. null or a number) is a TypeError.
        if (constructor.IsUndefined)
            return defaultConstructor;
        if (!constructor.IsObject)
            throw JSEngine.NewTypeError("ArrayBuffer constructor property is not an object");

        var species = constructor[(IJSSymbol)JSSymbol.species];
        if (species.IsNullOrUndefined)
            return defaultConstructor;

        if (!Function.JSConstructorOperations.IsConstructor(species))
            throw JSEngine.NewTypeError("ArrayBuffer species constructor is not a constructor");

        return species;
    }

    [JSExport("isView", Length = 1)]
    public static JSValue IsView(in Arguments a)
        => a.Get1() is JSTypedArray || a.Get1() is DataView.DataView
            ? BooleanTrue
            : BooleanFalse;

    internal byte[] buffer;
    internal bool isDetached;
    internal bool isImmutable;
    // Maximum byte length of a resizable ArrayBuffer, or -1 for a fixed-length buffer.
    // A resizable buffer is reallocated in place on resize(); views read buffer.buffer
    // live, so they observe the new length automatically.
    internal int maxByteLength = -1;
    // True for a SharedArrayBuffer (single-agent here), which the ArrayBuffer.prototype
    // methods reject.
    internal bool isShared;

    internal bool IsResizable => maxByteLength >= 0;

    public byte[] Buffer => buffer;

    [JSExport(Length = 1)]
    public JSArrayBuffer(in Arguments a) : this()
    {
        // Step 1: a plain call (no new.target) is a TypeError. This must precede every coercion.
        RequireConstructor("ArrayBuffer");
        var newTarget = Function.NewTargetPrototypeRead.Capture();

        // ToIndex(length) runs before the options bag is observed, matching the spec
        // AllocateArrayBuffer evaluation order. The byteLength-vs-maxByteLength RangeError is
        // thrown here, BEFORE OrdinaryCreateFromConstructor reads NewTarget.prototype — but the
        // host-side data-block allocation check (length must fit a host byte array) is deferred
        // until after that read, since OrdinaryCreateFromConstructor precedes CreateByteDataBlock
        // in the spec (test262 ArrayBuffer/data-allocation-after-object-creation).
        long length = LongByteLengthOf(a.Get1(), 0);
        long requestedMaxByteLength = ToMaxByteLengthOptionLong(a.GetAt(1));

        if (requestedMaxByteLength >= 0 && length > requestedMaxByteLength)
            throw JSEngine.NewRangeError("ArrayBuffer byteLength exceeds maxByteLength");

        // OrdinaryCreateFromConstructor — surface the NewTarget.prototype getter side effect now,
        // before the deferred data-block allocation check below. JSFunction.CreateInstance still
        // resolves and applies the prototype post-construction, from the value read here, so a throwing
        // subclass `get prototype` fires ahead of "ArrayBuffer allocation failed", and once.
        newTargetPrototype = newTarget.Read();

        if (length > int.MaxValue)
            throw JSEngine.NewRangeError("ArrayBuffer allocation failed");
        if (requestedMaxByteLength > int.MaxValue)
            throw JSEngine.NewRangeError("ArrayBuffer allocation failed");

        buffer = new byte[length];
        maxByteLength = requestedMaxByteLength < 0 ? -1 : (int)requestedMaxByteLength;
    }

    // GetArrayBufferMaxByteLengthOption: a non-object options bag (or a missing
    // maxByteLength) selects a fixed-length buffer (-1); otherwise ToIndex the option.
    internal static int ToMaxByteLengthOption(JSValue options)
    {
        if (options is not JSObject optionsObject)
            return -1;

        var maxByteLengthValue = optionsObject[KeyStrings.GetOrCreate("maxByteLength")];
        if (maxByteLengthValue.IsUndefined)
            return -1;

        return ByteLengthOf(maxByteLengthValue, 0);
    }

    // The long-returning variant used by the constructors so the int.MaxValue gate (host
    // allocation bound) can be deferred past OrdinaryCreateFromConstructor.
    internal static long ToMaxByteLengthOptionLong(JSValue options)
    {
        if (options is not JSObject optionsObject)
            return -1;

        var maxByteLengthValue = optionsObject[KeyStrings.GetOrCreate("maxByteLength")];
        if (maxByteLengthValue.IsUndefined)
            return -1;

        return LongByteLengthOf(maxByteLengthValue, 0);
    }

    /// <summary>
    /// ArrayBuffer / SharedArrayBuffer ( … ) step 1: throw a TypeError when NewTarget is undefined
    /// (called as a plain function, not via <c>new</c> / <c>Reflect.construct</c>). The instance
    /// prototype itself is resolved later (JSFunction.CreateInstance defers it past a successful
    /// construction), so this check must NOT read <see cref="JSEngine.NewTargetPrototype"/> — both
    /// because that read can invoke a user <c>get prototype</c> accessor and because the spec orders
    /// the argument-validation RangeErrors before object creation.
    /// </summary>
    private protected static void RequireConstructor(string name)
    {
        // A native [[Construct]] keeps its new.target in CurrentNewTarget, so both must be null to
        // be a plain call.
        if (JSEngine.NewTarget == null && (JSEngine.Current as IJSExecutionContext)?.CurrentNewTarget == null)
            throw JSEngine.NewTypeError($"Constructor {name} requires 'new'");
    }

    public JSArrayBuffer(int length) : this(IntrinsicPrototype()) => buffer = new byte[length];
    public JSArrayBuffer(byte[] buffer) : this(IntrinsicPrototype()) => this.buffer = buffer;

    // These two constructors are the engine's and the host's AllocateArrayBuffer(%ArrayBuffer%, …):
    // typed-array allocation, transfer, structured clone and host APIs that hand bytes in. Without
    // a prototype the generated constructor resolves one from the global `ArrayBuffer` binding,
    // which guest code may have replaced, deleted or turned into an accessor, so pass the realm's
    // intrinsic %ArrayBuffer.prototype% instead (JSPromise does the same for %Promise.prototype%).
    // Null — no realm yet — keeps the generated fallback.
    private static JSObject IntrinsicPrototype()
        => (JSEngine.Current as JSContext)?.IntrinsicArrayBufferPrototype;

    public override bool BooleanValue => true;

    public override double DoubleValue => double.NaN;

    public override bool Equals(JSValue value) => ReferenceEquals(this, value);

    public override JSValue InvokeFunction(in Arguments a) => throw JSEngine.NewTypeError($"{this} is not a function");

    public override bool StrictEquals(JSValue value) => ReferenceEquals(this, value);

    // ---------------------------------------------------------------
    // §2.9  ArrayBuffer.prototype.byteLength (getter)
    // ---------------------------------------------------------------

    // These ArrayBuffer.prototype accessors are not generic over a SharedArrayBuffer:
    // IsSharedArrayBuffer(O) is true → TypeError (SharedArrayBuffer.prototype defines its
    // own byteLength / maxByteLength / growable accessors instead).
    private void RejectShared(string accessor)
    {
        if (isShared)
            throw JSEngine.NewTypeError($"ArrayBuffer.prototype.{accessor} is not generic for SharedArrayBuffer");
    }

    [JSExport("byteLength")]
    public int ByteLength
    {
        get
        {
            RejectShared("byteLength");

            // §25.1.6.2 get ArrayBuffer.prototype.byteLength: if the buffer is
            // detached, return +0 rather than throwing.
            if (isDetached)
                return 0;

            return buffer.Length;
        }
    }

    // ---------------------------------------------------------------
    // §2.9  ArrayBuffer.prototype.detached (getter)
    // ---------------------------------------------------------------

    [JSExport("detached")]
    public bool Detached
    {
        get
        {
            RejectShared("detached");
            return isDetached;
        }
    }

    [JSExport("immutable")]
    public bool Immutable
    {
        get
        {
            RejectShared("immutable");
            return isImmutable;
        }
    }

    // ---------------------------------------------------------------
    // get ArrayBuffer.prototype.maxByteLength
    // ---------------------------------------------------------------

    [JSExport("maxByteLength")]
    public int MaxByteLength
    {
        get
        {
            RejectShared("maxByteLength");

            if (isDetached)
                return 0;

            // For a fixed-length buffer the spec defines maxByteLength as its byteLength.
            return IsResizable ? maxByteLength : buffer.Length;
        }
    }

    // ---------------------------------------------------------------
    // get ArrayBuffer.prototype.resizable
    // ---------------------------------------------------------------

    [JSExport("resizable")]
    public bool Resizable
    {
        get
        {
            RejectShared("resizable");
            return IsResizable;
        }
    }

    // ---------------------------------------------------------------
    // ArrayBuffer.prototype.resize(newLength)
    // ---------------------------------------------------------------

    [JSExport("resize", Length = 1)]
    internal JSValue Resize(in Arguments a)
    {
        var source = RequireArrayBuffer(a.This, "resize");

        // A fixed-length buffer cannot be resized; this is checked before the argument
        // is coerced (the spec validates IsFixedLengthArrayBuffer before ToIndex).
        if (!source.IsResizable)
            throw JSEngine.NewTypeError("ArrayBuffer.prototype.resize: buffer is not resizable");

        int newByteLength = ByteLengthOf(a.Get1(), 0);

        if (source.isDetached)
            throw JSEngine.NewTypeError("Cannot resize a detached ArrayBuffer");

        if (newByteLength > source.maxByteLength)
            throw JSEngine.NewRangeError("ArrayBuffer.prototype.resize: newLength exceeds maxByteLength");

        // Reallocate, preserving the overlapping prefix; grown bytes are zero. Views hold
        // the JSArrayBuffer (not the raw array) and read buffer.buffer on each access, so
        // they observe the new length without any further bookkeeping.
        var resized = new byte[newByteLength];
        System.Array.Copy(source.buffer, resized, Math.Min(source.buffer.Length, newByteLength));
        source.buffer = resized;

        return JSUndefined.Value;
    }

    // ---------------------------------------------------------------
    // §2.9.1  ArrayBuffer.prototype.transfer(newLength?)
    // ---------------------------------------------------------------

    [JSExport("transfer", Length = 0)]
    internal JSValue Transfer(in Arguments a)
        => TransferImpl(in a, "transfer", preserveResizability: true);

    // ---------------------------------------------------------------
    // §2.9.2  ArrayBuffer.prototype.transferToFixedLength(newLength?)
    // ---------------------------------------------------------------

    [JSExport("transferToFixedLength", Length = 0)]
    internal JSValue TransferToFixedLength(in Arguments a)
        => TransferImpl(in a, "transferToFixedLength", preserveResizability: false);

    // ArrayBufferCopyAndDetach: copies the source bytes into a new buffer of newLength and detaches
    // the source. With preserveResizability the new buffer keeps the source's maxByteLength (so a
    // resizable source yields a resizable result); transferToFixedLength always yields a fixed buffer.
    private JSValue TransferImpl(in Arguments a, string method, bool preserveResizability)
    {
        var source = RequireArrayBuffer(a.This, method);

        // Coerce newLength (ToIndex, which may invoke valueOf) BEFORE the detached /
        // immutable validation: the spec performs the argument conversion first, so
        // its side effects must run even when the method ultimately throws.
        int newLength = a.Length > 0
            ? ByteLengthOf(a.Get1(), source.buffer.Length)
            : source.buffer.Length;

        if (source.isDetached)
            throw JSEngine.NewTypeError("Cannot transfer a detached ArrayBuffer");
        if (source.isImmutable)
            throw JSEngine.NewTypeError("Cannot transfer an immutable ArrayBuffer");

        var newMaxByteLength = preserveResizability && source.IsResizable ? source.maxByteLength : -1;
        if (newMaxByteLength >= 0 && newLength > newMaxByteLength)
            throw JSEngine.NewRangeError("ArrayBuffer byteLength exceeds maxByteLength");

        var newBuffer = new byte[newLength];
        System.Array.Copy(source.buffer, newBuffer, Math.Min(source.buffer.Length, newLength));

        // Detach the source buffer.
        source.isDetached = true;
        source.buffer = System.Array.Empty<byte>();

        return new JSArrayBuffer(newBuffer) { maxByteLength = newMaxByteLength };
    }

    // ---------------------------------------------------------------
    // ArrayBuffer.prototype.transferToImmutable(newLength?)  [proposal]
    // ---------------------------------------------------------------

    [JSExport("transferToImmutable", Length = 0)]
    internal JSValue TransferToImmutable(in Arguments a)
    {
        var source = RequireArrayBuffer(a.This, "transferToImmutable");

        // Coerce newLength (ToIndex, may invoke valueOf) BEFORE the detached /
        // immutable validation, matching the spec evaluation order.
        int newLength = a.Length > 0
            ? ByteLengthOf(a.Get1(), source.buffer.Length)
            : source.buffer.Length;

        if (source.isDetached)
            throw JSEngine.NewTypeError("Cannot transfer a detached ArrayBuffer");
        if (source.isImmutable)
            throw JSEngine.NewTypeError("Cannot transfer an immutable ArrayBuffer");

        var newBuffer = new byte[newLength];
        System.Array.Copy(source.buffer, newBuffer, Math.Min(source.buffer.Length, newLength));

        // Detach the source buffer; the copy becomes a fixed-length immutable buffer.
        source.isDetached = true;
        source.buffer = System.Array.Empty<byte>();

        return new JSArrayBuffer(newBuffer) { isImmutable = true };
    }

    // ---------------------------------------------------------------
    // §2.9.3  ArrayBuffer.prototype.slice(begin, end)
    // ---------------------------------------------------------------

    [JSExport("slice")]
    internal JSValue Slice(in Arguments a)
    {
        var source = RequireArrayBuffer(a.This, "slice");
        if (source.isDetached)
            throw JSEngine.NewTypeError("Cannot slice a detached ArrayBuffer");

        int len = source.buffer.Length;
        var (beginVal, endVal) = a.Get2();

        int begin = IntegerOf(beginVal, 0);
        int end = IntegerOf(endVal, len);

        begin = (int)RelativeIndex.Clamped(begin, len);
        end = (int)RelativeIndex.Clamped(end, len);

        int newLen = Math.Max(end - begin, 0);
        var ctor = GetSpeciesConstructor(source);
        var created = ctor?.CreateInstance(CreateNumber(newLen)) ?? new JSArrayBuffer(newLen);
        if (created is not JSArrayBuffer target)
            throw JSEngine.NewTypeError("ArrayBuffer species constructor did not return an ArrayBuffer");
        if (target.isImmutable)
            throw JSEngine.NewTypeError("ArrayBuffer species constructor returned an immutable ArrayBuffer");

        if (ReferenceEquals(target, source))
            throw JSEngine.NewTypeError("ArrayBuffer species constructor returned the original ArrayBuffer");

        if (target.isDetached)
            throw JSEngine.NewTypeError("ArrayBuffer species constructor returned a detached ArrayBuffer");

        if (target.buffer.Length < newLen)
            throw JSEngine.NewTypeError("ArrayBuffer species constructor returned a too-small ArrayBuffer");

        // Steps 22 to 25: the arguments' conversion or the species constructor may have detached the source, which is refused,
        // or shrunk it, and then only the bytes it still has are copied.
        if (source.isDetached)
            throw JSEngine.NewTypeError("Cannot slice a detached ArrayBuffer");

        if (begin < source.buffer.Length)
            System.Array.Copy(source.buffer, begin, target.buffer, 0, Math.Min(newLen, source.buffer.Length - begin));

        return target;
    }

    // ---------------------------------------------------------------
    // ArrayBuffer.prototype.sliceToImmutable(begin, end)  [proposal]
    // ---------------------------------------------------------------

    [JSExport("sliceToImmutable")]
    internal JSValue SliceToImmutable(in Arguments a)
    {
        var source = RequireArrayBuffer(a.This, "sliceToImmutable");
        if (source.isDetached)
            throw JSEngine.NewTypeError("Cannot sliceToImmutable a detached ArrayBuffer");

        int len = source.buffer.Length;
        var (beginVal, endVal) = a.Get2();

        int begin = IntegerOf(beginVal, 0);
        int end = IntegerOf(endVal, len);

        begin = (int)RelativeIndex.Clamped(begin, len);
        end = (int)RelativeIndex.Clamped(end, len);

        // Steps 10 to 14: the arguments' conversion may have detached the source or shrunk it below the end.
        if (source.isDetached)
            throw JSEngine.NewTypeError("Cannot sliceToImmutable a detached ArrayBuffer");

        if (source.buffer.Length < end)
            throw JSEngine.NewRangeError("The ArrayBuffer was resized below the end of the slice");

        int newLen = Math.Max(end - begin, 0);
        var result = new JSArrayBuffer(newLen);
        result.isImmutable = true;
        System.Array.Copy(source.buffer, begin, result.buffer, 0, newLen);
        return result;
    }
}
