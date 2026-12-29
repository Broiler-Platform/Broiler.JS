using Broiler.ECMAScript.Numbers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Broiler.JavaScript.BuiltIns.Boolean;
using Broiler.JavaScript.BuiltIns.Generator;
using Broiler.JavaScript.ExpressionCompiler;
using Broiler.JavaScript.BuiltIns.Number;
using Broiler.JavaScript.BuiltIns.Symbol;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Engine.Extensions;
using Broiler.JavaScript.Engine.Core;

namespace Broiler.JavaScript.BuiltIns.Array.Typed;


// Broiler-AI:           Origin=AI; IP=Medium; Security=Medium; Resources=8; Fingerprint=TBF
// Broiler-Falsified-If: a view whose resizable buffer was shrunk below byteOffset plus its fixed extent still reports a non-zero length, so an element access indexes past the live buffer and raises a CLR exception instead of reading undefined
// Broiler-Human:        PENDING
[JSClassGenerator("TypedArray")]
public partial class JSTypedArray: JSObject, IJSIntegerIndexedObject
{
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: a canonical numeric string key such as '-0', '1.5' or 'NaN' is reported as an own property of the typed array
    // Broiler-Human:        PENDING
    internal protected override bool HasOwnProperty(in PropertyKey key)
    {
        if (key.Type == KeyType.UInt)
            return IsValidIntegerIndex(key.Index);

        if (key.Type == KeyType.String)
        {
            if (key.KeyString.Key == KeyStrings.length.Key)
                return true;
            if (TryGetCanonicalNumericIndex(key.KeyString, out var numericIndex))
                return IsValidIntegerIndex(numericIndex);
        }

        return base.HasOwnProperty(in key);
    }

    // ToIntegerOrInfinity (§7.1.5): this engine's ToNumber, then the shared library's operation, held
    // within int for the callers' clamps; an absent or undefined argument is the clause's default
    // (SJL-4.5).
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: an argument of 2**32 + 8 wraps to 8 instead of saturating to int.MaxValue
    // Broiler-Human:        PENDING
    internal static int IntegerOf(JSValue value, int defaultValue = 0)
    {
        if (value == null || value.IsUndefined)
            return defaultValue;

        var integer = IntegerConversions.ToIntegerOrInfinity(value.DoubleValue);
        return integer >= int.MaxValue ? int.MaxValue : integer <= int.MinValue ? int.MinValue : (int)integer;
    }

    // %TypedArray%.from and %TypedArray%.of are defined once on the %TypedArray%
    // intrinsic and inherited by every concrete TypedArray constructor, so e.g.
    // Int8Array.from === Float64Array.from. They use `this` (a.This) as the target
    // constructor, so they behave correctly for each subclass.
    [JSExport(Length = 1)]
    private static JSValue From(in Arguments a) => FromShared(in a);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=4; Fingerprint=TBF
    // Broiler-Falsified-If: an argument whose valueOf detaches the result's buffer makes a later element write raise a CLR exception instead of being dropped
    // Broiler-Human:        PENDING
    [JSExport]
    private static JSValue Of(in Arguments a)
    {
        var result = CreateTypedArrayFromConstructor(a.This, a.Length);
        for (int i = 0; i < a.Length; i++)
            result[(uint)i] = a[i];

        return result;
    }

    [JSExport]
    internal readonly JSArrayBuffer buffer;

    // The view's start offset within the buffer. Used internally for element indexing (it always
    // reflects the real offset); the JS-visible `byteOffset` getter (ByteOffset, below) reports 0 when
    // the view is detached or out of bounds.
    public readonly int byteOffset;

    // NOTE: BYTES_PER_ELEMENT is intentionally NOT exported here. Per spec it is a data
    // property defined on each concrete TypedArray constructor and its prototype (wired up in
    // PatchTypedArrayBuiltIns), not an accessor on %TypedArray%.prototype.
    internal readonly int bytesPerElement;

    // A length-tracking view (constructed with no explicit length over a *resizable*
    // ArrayBuffer) recomputes its element count from the live buffer byte length; a
    // fixed-length view stores the explicit count in explicitLength. `length` is computed
    // so a buffer resize() — which reallocates buffer.buffer — is observed immediately,
    // including a fixed-length view going out of bounds after a shrink.
    internal bool isLengthTracking;
    internal int explicitLength;

    [JSExport]
    internal int length => ComputeLength();

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: a length-tracking view whose byteOffset exceeds the buffer's byte length after a resize reports a negative or non-zero length instead of 0
    // Broiler-Human:        PENDING
    private int ComputeLength()
    {
        if (buffer == null || buffer.isDetached)
            return 0;

        var bufferByteLength = buffer.buffer.Length;

        // A shrink can leave the view's start past the end of the buffer.
        if (byteOffset > bufferByteLength)
            return 0;

        if (isLengthTracking)
            return (bufferByteLength - byteOffset) / bytesPerElement;

        // A fixed-length view backed by a resizable buffer is out of bounds (length 0)
        // once the buffer no longer spans its full extent.
        if ((long)byteOffset + (long)explicitLength * bytesPerElement > bufferByteLength)
            return 0;

        return explicitLength;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: byteLength of a fixed-length view left out of bounds by a buffer shrink reports its original extent instead of 0
    // Broiler-Human:        PENDING
    [JSExport]
    internal int ByteLength => length * bytesPerElement;

    // %TypedArray%.prototype.byteOffset: per spec the getter returns +0 when the view is out of bounds
    // (a resizable buffer shrank past it) or its buffer is detached, rather than the stored offset.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: byteOffset of a view whose buffer is detached, or that a shrink left out of bounds, reports the stored offset instead of 0
    // Broiler-Human:        PENDING
    [JSExport]
    internal int ByteOffset => buffer == null || buffer.isDetached || IsOutOfBounds ? 0 : byteOffset;

    // IsTypedArrayOutOfBounds: a view backed by a resizable buffer can be left out of bounds by a
    // shrink — a length-tracking view whose start is past the new end, or a fixed-length view whose
    // extent no longer fits. (A detached buffer is handled separately by ValidateTypedArray.)
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: a fixed-length view over a resizable buffer shrunk to one byte less than byteOffset plus its extent is reported in bounds
    // Broiler-Human:        PENDING
    internal bool IsOutOfBounds
    {
        get
        {
            if (buffer == null || buffer.isDetached) return false;
            var bufferByteLength = buffer.buffer.Length;
            if (byteOffset > bufferByteLength) return true;
            if (!isLengthTracking && (long)byteOffset + (long)explicitLength * bytesPerElement > bufferByteLength)
                return true;
            return false;
        }
    }

    // IsTypedArrayFixedLength: a length-tracking view, or any view onto a (non-shared) resizable
    // ArrayBuffer, is NOT fixed-length — its element count can change under it — so it can never be made
    // non-extensible. A view onto a fixed-length buffer, or onto a growable *shared* buffer, is fixed.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: a view with an explicit length over a non-shared resizable ArrayBuffer is reported fixed-length, so Object.preventExtensions succeeds on it
    // Broiler-Human:        PENDING
    internal bool IsFixedLength =>
        !isLengthTracking && !(buffer != null && buffer.IsResizable && !buffer.isShared);

    // [[PreventExtensions]] for an integer-indexed exotic object (10.4.5.2): it succeeds only for a
    // fixed-length view, so Object.{preventExtensions,seal,freeze} on a length-tracking / resizable-backed
    // typed array fails (a TypeError, even when the view is currently empty).
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: Object.preventExtensions on a length-tracking typed array makes it non-extensible instead of failing with TypeError
    // Broiler-Human:        PENDING
    public override bool PreventExtensions() => IsFixedLength && base.PreventExtensions();

    // ValidateTypedArray: the receiver's buffer must not be detached and the view must be in bounds;
    // otherwise the method is a TypeError. Called at the start of the %TypedArray%.prototype methods.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a prototype method called on a view whose resizable buffer shrank below its fixed extent proceeds instead of throwing TypeError
    // Broiler-Human:        PENDING
    internal void ValidateTypedArray(string method, bool write = false)
    {
        if (write && IsImmutable)
            throw JSEngine.NewTypeError($"TypedArray.prototype.{method} called on a TypedArray backed by an immutable ArrayBuffer");
        if (buffer == null || buffer.isDetached)
            throw JSEngine.NewTypeError($"TypedArray.prototype.{method} called on a TypedArray backed by a detached ArrayBuffer");
        if (IsOutOfBounds)
            throw JSEngine.NewTypeError($"TypedArray.prototype.{method} called on an out-of-bounds TypedArray");
    }

    // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: the Length property of a typed array whose buffer has been detached reports the element count it had before the detach instead of 0
    // Broiler-Human:        PENDING
    public override int Length { get => length; set => throw new NotSupportedException(); }
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: a typed array whose buffer is detached reports integer-indexed elements, so the freeze and seal paths treat it as non-empty
    // Broiler-Human:        PENDING
    public bool HasIntegerIndexedElements => length > 0 && !IsImmutable;

    // IsImmutableBuffer(O.[[ViewedArrayBuffer]]): no element can be written, and each is { [[Writable]]: false,
    // [[Configurable]]: false }, so that the array can be frozen (the immutable ArrayBuffer proposal).
    internal bool IsImmutable => buffer is { isImmutable: true };

    // Broiler-AI:           Origin=AI; IP=Low; Security=Low; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: new applied to the abstract %TypedArray% intrinsic returns an object instead of throwing TypeError
    // Broiler-Human:        PENDING
    public JSTypedArray(in Arguments a) : this(JSEngine.NewTargetPrototype) => throw JSEngine.NewTypeError("TypedArray is not a constructor");

    // Broiler-AI:           Origin=AI; IP=Medium; Security=Medium; Resources=8; Fingerprint=TBF
    // Broiler-Falsified-If: new Float64Array(0x20000001) wraps the element count times the element size to 8 bytes and yields a zero-length out-of-bounds view instead of throwing RangeError
    // Broiler-Human:        PENDING
    public JSTypedArray(in TypedArrayParameters p): this(p.prototype)
    {
        buffer = p.buffer;
        byteOffset = p.byteOffset;
        bytesPerElement = p.bytesPerElement;
        var len = p.length;

        if (p.copyFrom == null)
        {
            if (buffer == null)
            {
                buffer = new JSArrayBuffer(len * bytesPerElement);
                explicitLength = len < 0 ? 0 : len;
            }
            else
            {
                // InitializeTypedArrayFromArrayBuffer step 5: converting the arguments may have detached the buffer, which
                // is refused before its length is read.
                if (buffer.isDetached)
                    throw JSEngine.NewTypeError("Cannot construct a TypedArray on a detached ArrayBuffer");

                var byteLength = len;
                if (byteLength == -1)
                {
                    if (buffer.IsResizable)
                    {
                        // No explicit length over a resizable buffer → length-tracking view;
                        // its byte length floats with the buffer (no multiple-of-element
                        // constraint), validated only for offset/bounds below.
                        isLengthTracking = true;
                        byteLength = buffer.buffer.Length - byteOffset;
                    }
                    else
                    {
                        byteLength = buffer.buffer.Length - byteOffset;
                        if (byteLength % bytesPerElement != 0)
                            throw JSEngine.NewRangeError(string.Create(CultureInfo.InvariantCulture, $"byte length of TypedArray should be multiple of {bytesPerElement}"));

                        explicitLength = byteLength / bytesPerElement;
                    }
                }
                else
                {
                    var requestedByteLength = (long)byteLength * bytesPerElement;
                    if (requestedByteLength > int.MaxValue)
                        throw JSEngine.NewRangeError(string.Create(CultureInfo.InvariantCulture, $"Start offset {byteOffset} is outside the bounds of the buffer"));

                    byteLength = (int)requestedByteLength;
                    explicitLength = len;
                }

                if (byteOffset < 0 || (byteOffset % bytesPerElement) != 0)
                    throw JSEngine.NewRangeError(string.Create(CultureInfo.InvariantCulture, $"Start offset {byteOffset} is outside the bounds of the buffer"));

                if (byteLength < 0 || ((long)byteOffset + byteLength) > buffer.buffer.Length)
                    throw JSEngine.NewRangeError(string.Create(CultureInfo.InvariantCulture, $"Start offset {byteOffset} is outside the bounds of the buffer"));

            }
            return;
        }

        var source = p.copyFrom;

        // copy..
        len = -1;
        switch (source)
        {
            // A JSArray is NOT special-cased to a direct length+index copy: per
            // InitializeTypedArrayFromList the constructor must drain the source's
            // @@iterator into a list FIRST and only then convert each element to Number.
            // Reading lazily would let an element's valueOf mutate the array mid-copy
            // (iterated-array-changed-by-tonumber) and would ignore a replaced array
            // iterator (iterated-array-with-modified-array-iterator). It therefore falls
            // through to the len == -1 iterable path below (GetIterableEnumerator → @@iterator).
            case JSString @string:
                len = @string.Length;
                break;
            case JSTypedArray typed:
                // InitializeTypedArrayFromTypedArray: a source view left detached or out of bounds by
                // a resize has no usable element count, so it is a TypeError.
                if (typed.buffer == null || typed.buffer.isDetached || typed.IsOutOfBounds)
                    throw JSEngine.NewTypeError("Cannot construct a TypedArray from a detached or out-of-bounds TypedArray");
                len = typed.Length;
                break;
        }
        var copyByIndex = false;
        if (len == -1 && IsNonIterableArrayLike(source))
        {
            // No @@iterator method: %TypedArray%.from treats the source as an
            // array-like (ToObject, then ToLength(Get(source, "length"))). A
            // missing/undefined "length" yields 0 — a primitive (number, symbol,
            // boolean) or a plain object such as {} becomes a zero-length result.
            // This must never fall through to the iterator path below, which
            // throws "<source> is not iterable".
            len = source is JSObject arrayLike ? ToArrayLikeLength(arrayLike) : 0;
            copyByIndex = true;
        }

        IElementEnumerator en2 = null;
        /*
         * If length is unknown, create a List and get its count
         *
         */
        if (len == -1)
        {
            var en = source.GetIterableEnumerator();
            var elements = new List<JSValue>();
            while (en.MoveNext(out var hasValue, out var item, out var index))
            {
                if (hasValue)
                    elements.Add(item);
            }
            len = elements.Count;
            en2 = new ListElementEnumerator(elements.GetEnumerator());
        }
        else if (!copyByIndex)
        {
            // The array-like (copyByIndex) path reads source[i] directly; only the iterable / typed /
            // string paths need an element enumerator. GetElementEnumerator would re-inspect @@iterator
            // and throw for a source whose @@iterator is null, which the array-like path tolerates.
            en2 = source.GetElementEnumerator();
        }

        explicitLength = len;
        buffer = new JSArrayBuffer(len * bytesPerElement);

        if (source is JSTypedArray sameType && sameType.GetType() == GetType() && (p.map == null || p.map.IsUndefined))
        {
            // InitializeTypedArrayFromTypedArray step 11: the same element type clones the bytes, so
            // each element keeps its bit-level encoding (a NaN's sign and payload among them).
            if (len > 0)
                System.Array.Copy(sameType.buffer.buffer, sameType.byteOffset, buffer.buffer, 0, len * bytesPerElement);
        }
        else if (copyByIndex)
        {
            for (uint i = 0; i < length; i++)
            {
                var item = source[i];
                if (p.map == null || p.map.IsUndefined)
                {
                    this[i] = item;
                }
                else
                {
                    this[i] = p.map.Call(p.thisArg, item, new JSNumber(i));
                }
            }
        }
        else if (p.map == null || p.map.IsUndefined)
        {
            uint i = 0;
            while (en2.MoveNext(out var item))
            {
                this[i++] = item;
            }
        }
        else
        {
            uint i = 0;
            while (en2.MoveNext(out var item))
            {
                this[i] = p.map.Call(p.thisArg, item, new JSNumber(i));
                i++;
            }
        }
    }

    // LengthOfArrayLike(source) for the array-like constructor path: ToLength(Get(source, "length")) —
    // a missing/NaN/negative length becomes 0 and the value is clamped to 2^53-1 — then
    // AllocateTypedArrayBuffer must allocate len × elementSize bytes, so a length whose byte size
    // cannot fit a data block (e.g. {length: 2**53} or {length: 2**32}) is a RangeError rather than
    // silently wrapping to a smaller count.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: an array-like source with length 2**32 is truncated to a smaller element count instead of throwing RangeError
    // Broiler-Human:        PENDING
    private int ToArrayLikeLength(JSObject arrayLike)
    {
        // ToLength is the shared library's (SJL-4.5); the allocation limit is this engine's.
        var length = IntegerConversions.ToLength(arrayLike[KeyStrings.length].DoubleValue);
        if (length * bytesPerElement > int.MaxValue)
            throw JSEngine.NewRangeError("Invalid typed array length");

        return (int)length;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=7; Fingerprint=TBF
    // Broiler-Falsified-If: a constructor that returns a typed array backed by a detached buffer is accepted when the requested length is 0 instead of throwing TypeError
    // Broiler-Human:        PENDING
    internal static JSTypedArray CreateTypedArrayFromConstructor(JSValue constructor, long length)
    {
        var created = constructor.CreateInstance(new JSNumber(length));
        if (created is not JSTypedArray typedArray)
            throw JSEngine.NewTypeError("TypedArray constructor did not return a TypedArray");

        if (typedArray.Length < length)
            throw JSEngine.NewTypeError("TypedArray constructor returned a too-small TypedArray");

        // TypedArrayCreateFromConstructor is invoked with the `write` access intent
        // by %TypedArray%.from/of and the prototype methods that copy into the
        // result, so the produced typed array must be backed by a mutable
        // (non-immutable) buffer. Validated here, before any element is written.
        if (typedArray.buffer.isImmutable)
            throw JSEngine.NewTypeError("TypedArray constructor returned a typed array backed by an immutable ArrayBuffer");

        return typedArray;
    }

    /// <summary>
    /// Shared implementation of %TypedArray%.from ( source [ , mapfn [ , thisArg ] ] )
    /// following the spec's validation and error ordering (ES2024 23.2.2.1).
    /// The receiver C must be a constructor; mapfn must be undefined or callable,
    /// and that is verified BEFORE the source is observed (no @@iterator lookup,
    /// constructor call, length read, or element read happens first). The source
    /// is iterated through its @@iterator method when present, otherwise treated
    /// as an array-like, and the result is created by calling C with the resolved
    /// length so element coercion matches the receiver's element type.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=8; Fingerprint=TBF
    // Broiler-Falsified-If: an array-like source whose length is 2**32 reaches the target constructor as 2147483647 instead of its ToLength value
    // Broiler-Human:        PENDING
    internal static JSValue FromShared(in Arguments a)
    {
        var constructor = a.This;
        if (constructor is not IJSFunction)
            throw JSEngine.NewTypeError("%TypedArray%.from must be called with a constructor receiver");

        var (source, mapfn, thisArg) = a.Get3();

        // mapfn must be undefined or callable. Checked before the source is
        // touched in any way (the test asserts no side effects occur first).
        var mapping = false;
        if (!mapfn.IsUndefined)
        {
            if (!mapfn.IsFunction)
                throw JSEngine.NewTypeError("%TypedArray%.from: mapping function is not callable");
            mapping = true;
        }

        // GetMethod(source, @@iterator): a null/undefined source throws here (its
        // ToObject step), a non-callable non-nullish @@iterator throws, and an
        // absent/nullish @@iterator selects the array-like path below.
        var usingIterator = GetIteratorMethod(source);

        if (!usingIterator.IsUndefined)
        {
            var iterator = usingIterator.InvokeFunction(new Arguments(source));
            if (!iterator.IsObject)
                throw JSEngine.NewTypeError("Result of the Symbol.iterator method is not an object");

            var values = new List<JSValue>();
            var step = new JSIterator(iterator);
            while (step.MoveNext(out var item))
                values.Add(item);

            var target = CreateTypedArrayFromConstructor(constructor, values.Count);
            for (var k = 0; k < values.Count; k++)
            {
                var value = mapping ? mapfn.Call(thisArg, values[k], new JSNumber(k)) : values[k];
                target[(uint)k] = value;
            }

            return target;
        }

        // Array-like path: ToLength(Get(source, "length")), the shared library's (SJL-4.5); a missing
        // length is 0, and the constructor is asked for the whole length, 2**32 included.
        var length = IntegerConversions.ToLength(source[KeyStrings.length].DoubleValue);

        var arrayLikeTarget = CreateTypedArrayFromConstructor(constructor, length);
        for (var k = 0; k < length; k++)
        {
            var kValue = source[(uint)k];
            var value = mapping ? mapfn.Call(thisArg, kValue, new JSNumber(k)) : kValue;
            arrayLikeTarget[(uint)k] = value;
        }

        return arrayLikeTarget;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a source whose @@iterator is a non-callable object is treated as an array-like instead of throwing TypeError
    // Broiler-Human:        PENDING
    private static JSValue GetIteratorMethod(JSValue source)
    {
        // GetMethod(source, @@iterator). GetV performs ToObject(source) first, so a
        // null/undefined source throws here (covers from(), from(undefined), from(null)).
        if (source.IsNullOrUndefined)
            throw JSEngine.NewTypeError("Cannot convert undefined or null to object");

        var method = source[SymbolIterator];
        if (method.IsNullOrUndefined)
            return UndefinedValue;

        if (!method.IsFunction)
            throw JSEngine.NewTypeError("Symbol(Symbol.iterator) value is not callable");

        return method;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a constructor property whose @@species is null yields that constructor property instead of the default intrinsic constructor
    // Broiler-Human:        PENDING
    internal static JSValue GetSpeciesConstructor(JSTypedArray source)
    {
        var defaultConstructor = source.GetDefaultConstructor();

        var constructor = source[KeyStrings.constructor];
        if (constructor.IsUndefined)
            return defaultConstructor;

        if (!constructor.IsObject)
            throw JSEngine.NewTypeError("TypedArray constructor property is not an object");

        var species = constructor[(IJSSymbol)JSSymbol.species];
        if (species.IsNullOrUndefined)
            return defaultConstructor;

        if (species is not IJSFunction)
            throw JSEngine.NewTypeError("TypedArray species constructor is not a constructor");

        return species;
    }

    /// <summary>
    /// TypedArrayCreateSameType: the copy-on-change methods (<c>toReversed</c>,
    /// <c>toSorted</c>, <c>with</c>) build a new array of the SAME element type
    /// using the intrinsic constructor. They never consult <c>@@species</c> or the
    /// (possibly hijacked) <c>constructor</c> property, so a throwing
    /// <c>constructor</c> getter must not be triggered here.
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=7; Fingerprint=TBF
    // Broiler-Falsified-If: toReversed on a typed array whose constructor property has a throwing getter throws instead of returning a copy
    // Broiler-Human:        PENDING
    internal JSTypedArray CreateSameTypeTypedArray(int length)
        => CreateTypedArrayFromConstructor(GetDefaultConstructor(), length);

    /// <summary>
    /// Resolves the intrinsic constructor for this typed array kind (e.g.
    /// %Float64Array%), used as the default constructor by the species
    /// protocol when <c>constructor</c> or <c>@@species</c> is absent.
    /// </summary>
    /// <remarks>
    /// The default constructor must be obtained non-observably: it is the realm
    /// intrinsic for this typed array's element kind, not whatever the
    /// <c>constructor</c> property currently resolves to. Reading the prototype's
    /// <c>constructor</c> would be hijacked by tests that install a getter on
    /// <c>TA.prototype.constructor</c> (e.g. speciesctor-get-ctor-inherited),
    /// turning the default into <c>undefined</c> and breaking species creation.
    /// </remarks>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: after a script reassigns globalThis.Int8Array, toReversed on an existing Int8Array constructs through the replacement instead of the realm's intrinsic constructor
    // Broiler-Human:        PENDING
    private JSValue GetDefaultConstructor()
    {
        var kind = GetIntrinsicConstructorName();
        if (kind.HasValue && JSEngine.Current is JSObject global)
        {
            var intrinsic = global[kind];
            if (intrinsic is IJSFunction)
                return intrinsic;
        }

        // Fallback: the constructor reachable from the (intrinsic) prototype.
        if (GetCurrentPrototype() is JSObject intrinsicPrototype)
        {
            var constructor = intrinsicPrototype[KeyStrings.constructor];
            if (!constructor.IsNullOrUndefined)
                return constructor;
        }

        return this[KeyStrings.constructor];
    }

    /// <summary>
    /// The realm-global name of this typed array's intrinsic constructor, keyed
    /// off the concrete element type (never a user-observable property read).
    /// </summary>
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a concrete element type maps to the global name of a different element type, such as Uint8ClampedArray to Uint8Array, so its copies take the wrong element kind
    // Broiler-Human:        PENDING
    private KeyString GetIntrinsicConstructorName() => this switch
    {
        JSInt8Array => KeyStrings.GetOrCreate("Int8Array"),
        JSUInt8Array => KeyStrings.GetOrCreate("Uint8Array"),
        JSUint8ClampedArray => KeyStrings.GetOrCreate("Uint8ClampedArray"),
        JSInt16Array => KeyStrings.GetOrCreate("Int16Array"),
        JSUInt16Array => KeyStrings.GetOrCreate("Uint16Array"),
        JSInt32Array => KeyStrings.GetOrCreate("Int32Array"),
        JSUInt32Array => KeyStrings.GetOrCreate("Uint32Array"),
        JSBigInt64Array => KeyStrings.GetOrCreate("BigInt64Array"),
        JSBigUint64Array => KeyStrings.GetOrCreate("BigUint64Array"),
        JSFloat16Array => KeyStrings.GetOrCreate("Float16Array"),
        JSFloat32Array => KeyStrings.GetOrCreate("Float32Array"),
        JSFloat64Array => KeyStrings.GetOrCreate("Float64Array"),
        _ => KeyString.Empty
    };

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: a non-canonical numeric string such as '1e21', ' 1' or '01' is treated as a numeric index instead of an ordinary property key
    // Broiler-Human:        PENDING
    private static bool TryGetCanonicalNumericIndex(in KeyString key, out double numericIndex)
    {
        var metadata = key.Metadata;
        if (metadata.IsCanonicalNumericIndex)
        {
            numericIndex = metadata.CanonicalNumericIndex;
            return true;
        }

        return NumericKeys.IsCanonicalNumericString(key.Value.Value, out numericIndex);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: -0, a fractional index or an index equal to the live length is reported as a valid integer index
    // Broiler-Human:        PENDING
    private bool IsValidIntegerIndex(double numericIndex)
    {
        if (double.IsNaN(numericIndex)
            || double.IsInfinity(numericIndex)
            || Math.Truncate(numericIndex) != numericIndex)
        {
            return false;
        }

        if (numericIndex == 0 && double.IsNegativeInfinity(1 / numericIndex))
            return false;

        return numericIndex >= 0 && numericIndex < length;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a Symbol assigned to the key '-0' of a Float64Array is dropped without throwing TypeError
    // Broiler-Human:        PENDING
    internal virtual void ValidateElementValue(JSValue value) => _ = (value ?? JSUndefined.Value).DoubleValue;

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: an out-of-range index is reported present when the prototype chain carries a property with the same numeric name
    // Broiler-Human:        PENDING
    public override JSValue HasProperty(JSValue propertyKey)
    {
        // [[HasProperty]] for an integer-indexed exotic object: a canonical numeric
        // index resolves to IsValidIntegerIndex and never consults the prototype
        // chain (so an out-of-range index is absent even when the prototype carries
        // a same-named element). Non-numeric keys fall back to OrdinaryHasProperty.
        var key = propertyKey.ToKey(false);
        switch (key.Type)
        {
            case KeyType.UInt:
                return IsValidIntegerIndex(key.Index) ? BooleanTrue : BooleanFalse;

            case KeyType.String:
                if (TryGetCanonicalNumericIndex(key.KeyString, out var numericIndex))
                    return IsValidIntegerIndex(numericIndex) ? BooleanTrue : BooleanFalse;
                break;
        }

        return base.HasProperty(propertyKey);
    }

    // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: Object.getOwnPropertyDescriptor on a typed array returns a descriptor for 'length' although length is only an accessor on %TypedArray%.prototype
    // Broiler-Human:        PENDING
    public override JSValue GetOwnPropertyDescriptor(JSValue name)
    {
        var key = name.ToKey(false);
        switch (key.Type)
        {
            case KeyType.String:
                if (key.KeyString.Key == KeyStrings.length.Key)
                {
                    // FromPropertyDescriptor fields are themselves enumerable, writable,
                    // configurable own data properties; otherwise the returned descriptor
                    // reads as empty to Object.keys/JSON.stringify/structural compares.
                    var l = new JSObject();
                    l.FastAddValue(KeyStrings.value, new JSNumber(length), JSPropertyAttributes.EnumerableConfigurableValue);
                    l.FastAddValue(KeyStrings.writable, JSBoolean.False, JSPropertyAttributes.EnumerableConfigurableValue);
                    l.FastAddValue(KeyStrings.enumerable, JSBoolean.True, JSPropertyAttributes.EnumerableConfigurableValue);
                    return l;
                }
                break;
            case KeyType.UInt:
                if (key.Index < (uint)length)
                {
                    var l = new JSObject();
                    var v = GetValue(key.Index, this, false);
                    l.FastAddValue(KeyStrings.value, v, JSPropertyAttributes.EnumerableConfigurableValue);
                    var mutable = IsImmutable ? JSBoolean.False : JSBoolean.True;
                    l.FastAddValue(KeyStrings.writable, mutable, JSPropertyAttributes.EnumerableConfigurableValue);
                    l.FastAddValue(KeyStrings.enumerable, JSBoolean.True, JSPropertyAttributes.EnumerableConfigurableValue);
                    // Integer-indexed elements are configurable since ES2021
                    // ("normative: make TypedArray elements configurable").
                    l.FastAddValue(KeyStrings.configurable, mutable, JSPropertyAttributes.EnumerableConfigurableValue);
                    return l;

                }
                return JSUndefined.Value;
        }
        return base.GetOwnPropertyDescriptor(name);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: Object.defineProperty on an in-bounds index with a value whose valueOf counts its calls records two conversions for one element definition
    // Broiler-Human:        PENDING
    public override JSValue DefineProperty(uint key, JSObject pd)
    {
        // TypedArray [[DefineOwnProperty]] (ES2021+): for a valid integer index the
        // element behaves as { writable: true, enumerable: true, configurable: true },
        // so a descriptor that sets any of these to the opposite value, or that is an
        // accessor, is rejected (returns false -> TypeError in defineProperty). An
        // out-of-bounds index returns false WITHOUT converting the value (ToNumber
        // happens only at the final element-set step).
        if (key >= length)
            return JSBoolean.False;

        if (!pd.GetInternalProperty(KeyStrings.get, false).IsEmpty
            || !pd.GetInternalProperty(KeyStrings.set, false).IsEmpty)
        {
            return JSBoolean.False;
        }

        // Over an immutable buffer the element is { writable: false, enumerable: true, configurable: false }, and a descriptor
        // is accepted that changes nothing (ValidateAndApplyPropertyDescriptor).
        var mutable = !IsImmutable;
        if (!pd.GetInternalProperty(KeyStrings.configurable, false).IsEmpty && pd[KeyStrings.configurable].BooleanValue != mutable)
            return JSBoolean.False;

        if (!pd.GetInternalProperty(KeyStrings.enumerable, false).IsEmpty && !pd[KeyStrings.enumerable].BooleanValue)
            return JSBoolean.False;

        if (!pd.GetInternalProperty(KeyStrings.writable, false).IsEmpty && pd[KeyStrings.writable].BooleanValue != mutable)
            return JSBoolean.False;

        if (!mutable)
        {
            return pd.GetInternalProperty(KeyStrings.value, false).IsEmpty || pd[KeyStrings.value].Is(GetValue(key, this, false)).BooleanValue
                ? JSUndefined.Value
                : JSBoolean.False;
        }

        if (!pd.GetInternalProperty(KeyStrings.value, false).IsEmpty)
        {
            var value = pd[KeyStrings.value];
            ValidateElementValue(value);
            SetValue(key, value, this, true);
        }

        return JSUndefined.Value;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: defining the key '-0' or '1.5' on a typed array creates an ordinary own property instead of returning false
    // Broiler-Human:        PENDING
    public override JSValue DefineProperty(in KeyString name, JSObject pd)
    {
        if (TryGetCanonicalNumericIndex(name, out var numericIndex))
        {
            // Out-of-bounds (invalid) integer index: return false without ToNumber.
            // The valid-index path delegates to the uint overload, which validates
            // and writes the value.
            if (!IsValidIntegerIndex(numericIndex))
                return JSBoolean.False;

            return DefineProperty((uint)numericIndex, pd);
        }

        return base.DefineProperty(name, pd);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: reading the key '1.5' or '-0' of a typed array returns a value inherited from the prototype chain instead of undefined
    // Broiler-Human:        PENDING
    internal protected override JSValue GetValue(KeyString key, JSValue receiver, bool throwError = true)
    {
        // [[Get]] for an integer-indexed exotic object (10.4.5.4): a canonical
        // numeric index is resolved via IntegerIndexedElementGet — the element for
        // a valid index, otherwise undefined — and never falls through to
        // OrdinaryGet, so an invalid/out-of-bounds index must not consult the
        // prototype chain.
        if (TryGetCanonicalNumericIndex(key, out var numericIndex))
        {
            if (IsValidIntegerIndex(numericIndex))
                return GetValue((uint)numericIndex, receiver, throwError);

            return JSUndefined.Value;
        }

        return base.GetValue(key, receiver, throwError);
    }

    // Generic Array.prototype methods (indexOf / lastIndexOf …) probe elements through
    // TryGetElement rather than the indexer. A typed array stores its data in the backing buffer,
    // not the ordinary element map, so the JSObject default would report every index as absent;
    // resolve a valid in-bounds index to its element here (out-of-bounds / detached is "absent").
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: Array.prototype.indexOf applied to a typed array whose buffer is detached reports an element found at index 0
    // Broiler-Human:        PENDING
    internal override bool TryGetElement(uint i, out JSValue value)
    {
        if (IsValidIntegerIndex(i))
        {
            value = GetValue(i, this, false);
            return true;
        }

        value = null;
        return false;
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: assigning to the key '-0' of a typed array a value whose valueOf throws completes silently instead of propagating the exception
    // Broiler-Human:        PENDING
    internal protected override bool SetValue(KeyString name, JSValue value, JSValue receiver, bool throwError = true)
    {
        if (TryGetCanonicalNumericIndex(name, out var numericIndex))
        {
            if (IsImmutable)
                return RefuseWrite(throwError);

            // [[Set]] for an integer-indexed exotic object (10.4.5.5). A null
            // receiver denotes a direct write (the object itself is the receiver).
            if (receiver is null || ReferenceEquals(receiver, this))
            {
                // SameValue(O, Receiver): TypedArraySetElement always coerces the
                // value (ToNumber/ToBigInt → valueOf) before the validity check,
                // even for an out-of-bounds index, then writes only when valid.
                ValidateElementValue(value);
                if (IsValidIntegerIndex(numericIndex))
                    return SetValue((uint)numericIndex, value, receiver, throwError);

                return true;
            }

            // Receiver is some other object: an invalid index is a silent no-op
            // (no coercion); a valid index falls through to OrdinarySet so the
            // value is written to the receiver, not the typed array.
            if (!IsValidIntegerIndex(numericIndex))
                return true;
        }

        return base.SetValue(name, value, receiver, throwError);
    }

    // §10.4.5.5 [[Set]] for an indexed write whose Receiver is not this typed
    // array. The element is never coerced or stored in this buffer: a valid index
    // delegates to OrdinarySet (writing on the Receiver), an out-of-bounds index
    // is a successful no-op. Returns true when fully handled (the per-type
    // SetValue(uint) returns `result`); false when this is a normal direct write
    // (null receiver or SameValue(O, Receiver)) that should coerce and store.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=2; Fingerprint=TBF
    // Broiler-Falsified-If: Reflect.set with a valid index and a plain-object receiver writes the coerced value into the typed array's buffer instead of onto the receiver
    // Broiler-Human:        PENDING
    private protected bool TrySetForeignReceiver(uint index, JSValue value, JSValue receiver, bool throwError, out bool result)
    {
        // Over an immutable buffer [[Set]] of any index is false, whatever the receiver, and converts no value.
        if (IsImmutable)
        {
            result = RefuseWrite(throwError);
            return true;
        }

        if (receiver is null || ReferenceEquals(receiver, this))
        {
            result = false;
            return false;
        }

        // §10.4.5.5 step 3 (O is not the Receiver, valid index): OrdinarySet returns
        // the result of OrdinarySetWithOwnDescriptor with O's own integer-indexed data
        // descriptor — the value is written onto the Receiver (never coerced, never
        // stored in this buffer), and O's own prototype chain (e.g. a setter installed
        // on %TypedArray%.prototype[index]) is NOT consulted. SetIndexOnReceiver
        // applies exactly that algorithm to the Receiver. An out-of-bounds index is a
        // successful no-op.
        result = index < length
            ? SetIndexOnReceiver(index, value, receiver, JSPropertyAttributes.EnumerableConfigurableValue, throwError)
            : true;
        return true;
    }

    private static bool RefuseWrite(bool throwError)
        => throwError ? throw JSEngine.NewTypeError("Cannot write into a TypedArray backed by an immutable ArrayBuffer") : false;

    public override bool BooleanValue => true;
    // No DoubleValue override: a typed array coerces to a number via the ordinary
    // ToPrimitive path (JSObject.DoubleValue) so that @@toPrimitive / a custom
    // valueOf / toString is honoured (e.g. `Number(new Int8Array([5]))` === 5, and
    // a throwing valueOf propagates when the array is used as a typed-array element).
    public override bool Equals(JSValue value) => ReferenceEquals(this, value);

    // Broiler-AI:           Origin=Ported; IP=Medium; Security=Low; Resources=4; Fingerprint=TBF
    // Broiler-Falsified-If: calling a typed array as a function returns a value instead of throwing TypeError
    // Broiler-Human:        PENDING
    public override JSValue InvokeFunction(in Arguments a) => throw JSEngine.NewTypeError($"{this} is not a function");

    public override bool StrictEquals(JSValue value) => ReferenceEquals(this, value);

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=3; Fingerprint=TBF
    // Broiler-Falsified-If: delete of the key '-0' on a typed array returns false instead of true
    // Broiler-Human:        PENDING
    public override JSValue Delete(in KeyString key)
    {
        if (TryGetCanonicalNumericIndex(key, out var numericIndex))
            return IsValidIntegerIndex(numericIndex) ? JSBoolean.False : JSBoolean.True;

        return base.Delete(key);
    }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=0; Fingerprint=TBF
    // Broiler-Falsified-If: delete of an in-bounds index returns true instead of false
    // Broiler-Human:        PENDING
    public override JSValue Delete(uint key) => key < length ? JSBoolean.False : JSBoolean.True;

    // Broiler-AI:           Origin=Ported; IP=Medium; Security=Low; Resources=4; Fingerprint=TBF
    // Broiler-Falsified-If: the CLR string of a typed array whose buffer was detached lists the old elements instead of being empty
    // Broiler-Human:        PENDING
    public override string ToString()
    {
        var sb = new StringBuilder();
        for (int i = 0; i < length; i++)
        {
            if (i != 0)
            {
                sb.Append(',');
            }

            sb.Append(this[(uint)i].ToString());
        }
        return sb.ToString();
    }

    public override string ToDetailString() => ToString();

    // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: the enumerator it returns yields the element at index 1 first instead of the element at index 0
    // Broiler-Human:        PENDING
    public override IElementEnumerator GetElementEnumerator() => new ElementEnumerator(this);

    // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: an enumerator created with startIndex 3 yields the element at index 2 or index 4 first
    // Broiler-Human:        PENDING
    internal IElementEnumerator GetElementEnumerator(int startIndex) => new ElementEnumerator(this, startIndex);

    // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: the entry yielded for index 2 carries the element stored at a different index
    // Broiler-Human:        PENDING
    internal IElementEnumerator GetEntries() => new EntryEnumerator(this);

    // [[OwnPropertyKeys]] for a typed array is the integer indices followed by the
    // ordinary string-keyed own properties (and then symbols, handled separately).
    // The base KeyEnumerator already yields the indices via the overridden
    // GetElementEnumerator, so deferring to it also surfaces extra own properties
    // (e.g. `ta.foo = 1`) to getOwnPropertyNames / for-in / Object.is{Sealed,Frozen}
    // instead of dropping them as an indices-only enumerator did.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: Object.getOwnPropertyNames on a typed array carrying an extra own property foo omits foo or lists it before the integer indices
    // Broiler-Human:        PENDING
    public override IElementEnumerator GetAllKeys(bool showEnumerableOnly = true, bool inherited = true) => base.GetAllKeys(showEnumerableOnly, inherited);

    // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: the key iterator yields an index equal to or greater than the length the array had when the iterator was created
    // Broiler-Human:        PENDING
    internal JSGenerator GetKeys() => new(new IntKeyEnumerator(length), "Array Iterator");

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: a source whose @@iterator is null is iterated instead of being consumed as an array-like
    // Broiler-Human:        PENDING
    private static bool IsNonIterableArrayLike(JSValue source) =>
        // GetMethod(source, @@iterator) treats a null @@iterator the same as an absent (undefined) one,
        // so a source whose @@iterator is null/undefined is consumed as an array-like, not iterated.
        SymbolIterator == null || source.PropertyOrUndefined(SymbolIterator).IsNullOrUndefined;

    // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: after the buffer is shrunk mid-iteration the enumerator yields an element at an index at or past the new length
    // Broiler-Human:        PENDING
    struct ElementEnumerator(JSTypedArray typedArray, int startIndex = 0) : IElementEnumerator
    {
        private int index = startIndex - 1;

        // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: the reported index differs from the index of the element returned with it
        // Broiler-Human:        PENDING
        public bool MoveNext(out bool hasValue, out JSValue value, out uint index)
        {
            if (++this.index < typedArray.length)
            {
                hasValue = true;
                index = (uint)this.index;
                value = typedArray[index];
                return true;
            }

            hasValue = false;
            index = 0;
            value = JSUndefined.Value;
            return false;
        }

        // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: a call after the last element returns true or a value other than undefined
        // Broiler-Human:        PENDING
        public bool MoveNext(out JSValue value)
        {
            if (++index < typedArray.length)
            {
                value = typedArray[(uint)index];
                return true;
            }

            value = JSUndefined.Value;
            return false;
        }

        // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: a call after the last element yields undefined instead of the supplied default
        // Broiler-Human:        PENDING
        public bool MoveNextOrDefault(out JSValue value, JSValue @default)
        {
            if (++index < typedArray.length)
            {
                value = typedArray[(uint)index];
                return true;
            }

            value = @default;
            return false;
        }

        // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: a call after the last element yields undefined instead of the supplied default
        // Broiler-Human:        PENDING
        public JSValue NextOrDefault(JSValue @default)
        {
            if (++index < typedArray.length)
            {
                return typedArray[(uint)index];
            }

            return @default;
        }
    }

    // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: after the buffer is shrunk mid-iteration the enumerator produces an entry pair for an index at or past the new length
    // Broiler-Human:        PENDING
    struct EntryEnumerator(JSTypedArray typedArray) : IElementEnumerator
    {
        private int index = -1;

        // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: the first element of an entry pair differs from the index reported with it
        // Broiler-Human:        PENDING
        public bool MoveNext(out bool hasValue, out JSValue value, out uint index)
        {
            if (++this.index < typedArray.length)
            {
                hasValue = true;
                index = (uint)this.index;
                value = new JSArray(new JSNumber(index), typedArray[index]);
                return true;
            }

            hasValue = false;
            index = 0;
            value = JSUndefined.Value;
            return false;
        }

        // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: a call after the last element returns true or a value other than undefined
        // Broiler-Human:        PENDING
        public bool MoveNext(out JSValue value)
        {
            if (++index < typedArray.length)
            {
                value = new JSArray(new JSNumber(index), typedArray[(uint)index]);
                return true;
            }

            value = JSUndefined.Value;
            return false;
        }

        // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: a call after the last element yields undefined instead of the supplied default
        // Broiler-Human:        PENDING
        public bool MoveNextOrDefault(out JSValue value, JSValue @default)
        {
            if (++index < typedArray.length)
            {
                value = new JSArray(new JSNumber(index), typedArray[(uint)index]);
                return true;
            }

            value = @default;
            return false;
        }
        // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: a call after the last element yields undefined instead of the supplied default
        // Broiler-Human:        PENDING
        public JSValue NextOrDefault(JSValue @default)
        {
            if (++index < typedArray.length)
            {
                return new JSArray(new JSNumber(index), typedArray[(uint)index]);
            }

            return @default;
        }
    }

    // Broiler-AI:           Origin=AI; IP=None; Security=None; Resources=0; Fingerprint=TBF
    // Broiler-Human:        PENDING
    internal enum ArrayIteratorKind { Key, Value, Entry }

    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: values() returns an iterator that yields keys, or entries() one that yields bare values
    // Broiler-Human:        PENDING
    internal JSGenerator GetArrayIterator(ArrayIteratorKind kind) => new(new ArrayIteratorEnumerator(this, kind), "Array Iterator");

    // The %ArrayIteratorPrototype%.next semantics for a typed array (CreateArrayIterator): each step
    // re-derives the length from the live buffer and, if the view's buffer is detached or the view has
    // been left out of bounds by a resize, throws a TypeError. A length-tracking view simply yields fewer
    // elements after a shrink (no throw); a fixed-length view that no longer fits throws.
    // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
    // Broiler-Falsified-If: an iterator over a fixed-length view keeps yielding after a buffer shrink leaves the view out of bounds instead of throwing TypeError
    // Broiler-Human:        PENDING
    sealed class ArrayIteratorEnumerator(JSTypedArray typedArray, ArrayIteratorKind kind) : IElementEnumerator
    {
        private int index = -1;

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: a next() call after the buffer is detached mid-iteration returns a result instead of throwing TypeError
        // Broiler-Human:        PENDING
        private bool Step(out JSValue value, out uint idx)
        {
            if (typedArray.buffer == null || typedArray.buffer.isDetached || typedArray.IsOutOfBounds)
                throw JSEngine.NewTypeError("TypedArray iterator: the backing ArrayBuffer is detached or out of bounds");

            if (++index < typedArray.length)
            {
                idx = (uint)index;
                value = kind switch
                {
                    ArrayIteratorKind.Key => new JSNumber(index),
                    ArrayIteratorKind.Value => typedArray[(uint)index],
                    _ => new JSArray(new JSNumber(index), typedArray[(uint)index]),
                };
                return true;
            }

            idx = 0;
            value = JSUndefined.Value;
            return false;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: hasValue is reported true for the call that exhausts the iterator
        // Broiler-Human:        PENDING
        public bool MoveNext(out bool hasValue, out JSValue value, out uint idx)
        {
            hasValue = Step(out value, out idx);
            return hasValue;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: a call after the iterator is exhausted returns true
        // Broiler-Human:        PENDING
        public bool MoveNext(out JSValue value) => Step(out value, out _);

        // Broiler-AI:           Origin=Ported; IP=Medium; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: a call after the iterator is exhausted yields undefined instead of the supplied default
        // Broiler-Human:        PENDING
        public bool MoveNextOrDefault(out JSValue value, JSValue @default)
        {
            if (Step(out value, out _)) return true;
            value = @default;
            return false;
        }

        // Broiler-AI:           Origin=AI; IP=Low; Security=Medium; Resources=1; Fingerprint=TBF
        // Broiler-Falsified-If: a call after the iterator is exhausted yields undefined instead of the supplied default
        // Broiler-Human:        PENDING
        public JSValue NextOrDefault(JSValue @default) => Step(out var value, out _) ? value : @default;
    }
}
