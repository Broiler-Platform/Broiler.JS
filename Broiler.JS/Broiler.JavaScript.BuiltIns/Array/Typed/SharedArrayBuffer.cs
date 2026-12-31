using System;
using Broiler.JavaScript.ExpressionCompiler;
using Broiler.JavaScript.BuiltIns.Symbol;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Engine.Extensions;
using Broiler.JavaScript.Engine.Core;
using Broiler.ECMAScript.Text;

namespace Broiler.JavaScript.BuiltIns.Array.Typed;

// ES2025 SharedArrayBuffer: an ArrayBuffer that can never be detached, transferred, or
// made immutable, and that grows (never shrinks) when growable. Two agents share its bytes
// only where a host carries its SharedMemory from one to the other. It shares the C#
// JSArrayBuffer base purely for storage/view reuse; the JS-level prototype chain is
// independent (it does NOT inherit ArrayBuffer.prototype), and the ArrayBuffer.prototype
// methods reject a SharedArrayBuffer receiver.
// [JSBaseClass("Object")]: SharedArrayBuffer reuses the JSArrayBuffer C# storage but its
// JS prototype chain is Object.prototype (it does NOT inherit ArrayBuffer.prototype). The
// attribute suppresses the generator's default base-class prototype wiring.
// Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=7; Fingerprint=TBF
// Broiler-Falsified-If: slice or grow copies bytes from outside the source buffer's current length, or grow leaves the buffer shorter than it was
// Broiler-Human:        PENDING
[JSClassGenerator("SharedArrayBuffer"), JSBaseClass("Object")]
public partial class SharedArrayBuffer : JSArrayBuffer
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=7; Fingerprint=TBF
    // Broiler-Falsified-If: new SharedArrayBuffer(2147483600) ends in a host OutOfMemoryException surfaced as a plain Error instead of a RangeError, because only lengths above 2147483647 are rejected before the byte array is allocated
    // Broiler-Human:        PENDING
    [JSExport(Length = 1)]
    public SharedArrayBuffer(in Arguments a) : base()
    {
        // Step 1: a plain call is a TypeError; then validate byteLength vs maxByteLength — both
        // before the instance prototype is resolved (deferred to JSFunction.CreateInstance), so a
        // throwing new.target `get prototype` is never observed.
        RequireConstructor("SharedArrayBuffer");
        var newTarget = Function.NewTargetPrototypeRead.Capture();

        long length = LongByteLengthOf(a.Get1(), 0);
        long requestedMaxByteLength = ToMaxByteLengthOptionLong(a.GetAt(1));

        if (requestedMaxByteLength >= 0 && length > requestedMaxByteLength)
            throw JSEngine.NewRangeError("SharedArrayBuffer byteLength exceeds maxByteLength");

        // OrdinaryCreateFromConstructor precedes CreateSharedByteDataBlock in the spec —
        // surface the NewTarget.prototype getter here so a throwing subclass `get prototype`
        // fires ahead of the host-side allocation RangeError (test262
        // SharedArrayBuffer/data-allocation-after-object-creation).
        newTargetPrototype = newTarget.Read();

        if (length > int.MaxValue)
            throw JSEngine.NewRangeError("SharedArrayBuffer allocation failed");
        if (requestedMaxByteLength > int.MaxValue)
            throw JSEngine.NewRangeError("SharedArrayBuffer allocation failed");

        buffer = new byte[length];
        maxByteLength = requestedMaxByteLength < 0 ? -1 : (int)requestedMaxByteLength;
        isShared = true;
        Waiters = new WaiterList();
    }

    /// <summary>
    /// A SharedArrayBuffer of the realm that is current over memory another agent shares. The host calls it on the thread
    /// that runs that realm's code.
    /// </summary>
    internal SharedArrayBuffer(SharedMemory memory)
        : base((Intrinsics.Constructor(KeyStrings.GetOrCreate("SharedArrayBuffer")) as Function.JSFunction)?.prototype)
    {
        ArgumentNullException.ThrowIfNull(memory);
        buffer = memory.Bytes;
        isShared = true;
        Waiters = memory.Waiters;
    }

    /// <summary>
    /// This buffer's memory, for the host to give to another agent, which reads and writes the same bytes from then on. The
    /// host calls it on the thread that runs this realm's code.
    /// </summary>
    /// <exception cref="JSException">The buffer is growable. Growing one replaces its bytes, which another agent would not
    /// see.</exception>
    internal SharedMemory ShareMemory()
    {
        if (IsGrowable)
            throw JSEngine.NewTypeError("A growable SharedArrayBuffer cannot be shared with another agent");

        Waiters.CrossAgents();
        return new SharedMemory(buffer, Waiters);
    }

    internal WaiterList Waiters { get; }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: SharedArrayBuffer.prototype.grow or slice called on a plain ArrayBuffer operates on it instead of throwing a TypeError
    // Broiler-Human:        PENDING
    private static SharedArrayBuffer RequireShared(JSValue value, string methodName)
    {
        if (value is SharedArrayBuffer shared)
            return shared;

        throw JSEngine.NewTypeError($"SharedArrayBuffer.prototype.{methodName} called on incompatible receiver");
    }

    // A growable SharedArrayBuffer reports its maximum; a non-growable one reports its
    // (immutable) byteLength.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: grow succeeds on a SharedArrayBuffer constructed without a maxByteLength option
    // Broiler-Human:        PENDING
    internal bool IsGrowable => maxByteLength >= 0;

    // get SharedArrayBuffer.prototype.byteLength
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: the byteLength getter reports a size other than the current data block's after a successful grow
    // Broiler-Human:        PENDING
    [JSExport("byteLength")]
    public int SharedByteLength => buffer.Length;

    // get SharedArrayBuffer.prototype.maxByteLength
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: maxByteLength on a non-growable SharedArrayBuffer reports -1 instead of its byteLength
    // Broiler-Human:        PENDING
    [JSExport("maxByteLength")]
    public int SharedMaxByteLength => IsGrowable ? maxByteLength : buffer.Length;

    // get SharedArrayBuffer.prototype.growable
    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: growable reports true for a SharedArrayBuffer built without a maxByteLength option
    // Broiler-Human:        PENDING
    [JSExport("growable")]
    public bool Growable => IsGrowable;

    // SharedArrayBuffer.prototype.grow(newLength)
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=7; Fingerprint=TBF
    // Broiler-Falsified-If: growing a buffer whose maxByteLength is 2147483647 to 2147483600 ends in a host OutOfMemoryException surfaced as a plain Error instead of a RangeError
    // Broiler-Human:        PENDING
    [JSExport("grow", Length = 1)]
    internal JSValue Grow(in Arguments a)
    {
        var source = RequireShared(a.This, "grow");

        if (!source.IsGrowable)
            throw JSEngine.NewTypeError("SharedArrayBuffer.prototype.grow: buffer is not growable");

        int newByteLength = ByteLengthOf(a.Get1(), 0);

        // A SharedArrayBuffer may only grow: a request below the current length, or above
        // the maximum, is a RangeError.
        if (newByteLength < source.buffer.Length || newByteLength > source.maxByteLength)
            throw JSEngine.NewRangeError("SharedArrayBuffer.prototype.grow: invalid new length");

        var grown = new byte[newByteLength];
        System.Array.Copy(source.buffer, grown, source.buffer.Length);
        source.buffer = grown;

        return JSUndefined.Value;
    }

    // SharedArrayBuffer.prototype.slice(begin, end)
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=7; Fingerprint=TBF
    // Broiler-Falsified-If: a species constructor that returns a SharedArrayBuffer shorter than the requested slice is accepted and the copy runs past the end of that buffer
    // Broiler-Human:        PENDING
    [JSExport("slice")]
    internal JSValue SharedSlice(in Arguments a)
    {
        var source = RequireShared(a.This, "slice");

        int len = source.buffer.Length;
        var (beginVal, endVal) = a.Get2();

        int begin = IntegerOf(beginVal, 0);
        int end = IntegerOf(endVal, len);

        begin = (int)RelativeIndex.Clamped(begin, len);
        end = (int)RelativeIndex.Clamped(end, len);

        int newLen = Math.Max(end - begin, 0);

        // The new buffer is allocated through SpeciesConstructor(O, %SharedArrayBuffer%); the
        // result must itself be a (distinct, large-enough) SharedArrayBuffer.
        var ctor = GetSharedSpeciesConstructor(source);
        var created = ctor?.CreateInstance(CreateNumber(newLen)) ?? new SharedArrayBuffer(newLen);
        if (created is not SharedArrayBuffer target)
            throw JSEngine.NewTypeError("SharedArrayBuffer species constructor did not return a SharedArrayBuffer");
        if (ReferenceEquals(target, source))
            throw JSEngine.NewTypeError("SharedArrayBuffer species constructor returned the original SharedArrayBuffer");
        if (target.buffer.Length < newLen)
            throw JSEngine.NewTypeError("SharedArrayBuffer species constructor returned a too-small SharedArrayBuffer");

        System.Array.Copy(source.buffer, begin, target.buffer, 0, newLen);
        return target;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a constructor property of null or a number falls back to the intrinsic SharedArrayBuffer instead of throwing a TypeError
    // Broiler-Human:        PENDING
    private static JSValue GetSharedSpeciesConstructor(SharedArrayBuffer source)
    {
        var defaultConstructor = Intrinsics.Constructor(KeyStrings.GetOrCreate("SharedArrayBuffer"));
        var constructor = source[KeyStrings.constructor];
        // SpeciesConstructor: only an undefined "constructor" falls back to the default; any other
        // non-object value (e.g. null or a number) is a TypeError.
        if (constructor.IsUndefined)
            return defaultConstructor;
        if (!constructor.IsObject)
            throw JSEngine.NewTypeError("SharedArrayBuffer constructor property is not an object");

        var species = constructor[(IJSSymbol)JSSymbol.species];
        if (species.IsNullOrUndefined)
            return defaultConstructor;

        if (species is not IJSFunction)
            throw JSEngine.NewTypeError("SharedArrayBuffer species constructor is not a constructor");

        return species;
    }

    // Internal allocation used by slice; not reachable from JS without `new`.
    // Not base(length): that is AllocateArrayBuffer(%ArrayBuffer%), which takes %ArrayBuffer.prototype%.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=7; Fingerprint=TBF
    // Broiler-Falsified-If: a buffer made by this constructor is accepted by the ArrayBuffer.prototype accessors instead of being rejected as shared
    // Broiler-Human:        PENDING
    private SharedArrayBuffer(int length) : base()
    {
        buffer = new byte[length];
        isShared = true;
        Waiters = new WaiterList();
    }
}
