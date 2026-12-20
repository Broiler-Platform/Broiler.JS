using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Broiler.JavaScript.ExpressionCompiler;
using Broiler.JavaScript.BuiltIns.Error;
using Broiler.JavaScript.BuiltIns.Number;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Engine.Core;

namespace Broiler.JavaScript.BuiltIns.Array;

[JSBaseClass("Object")]
[JSFunctionGenerator("Array")]

public partial class JSArray : JSObject
{
    /// <summary>
    /// Arrays track their NAMED properties by shape, so an inline cache can reach them
    /// (roadmap item 2-2). Elements are untouched by this and remain outside the shape.
    /// </summary>
    /// <remarks>
    /// Earned by not writing any named property of its own with a bare <c>ownProperties.Put</c>:
    /// an array's only exotic named property is <c>length</c>, which is served from
    /// <see cref="_length"/> by <see cref="HasOwnProperty"/> and the indexer below rather than
    /// stored, and which therefore never appears in a shape and never needs to. That is the
    /// invariant <c>SupportsShapeTracking</c> requires — the shape's keys are the object's
    /// complete set of own named properties — and it is also the reason this buys nothing for
    /// <c>a.length</c>: a computed exotic property cannot live in a slot, so a cache cannot
    /// reach it however wide eligibility gets. What it does reach is a named property script
    /// puts on an array, which was a 100% cache miss before.
    /// <para>
    /// Exact-type rather than <c>true</c>, matching the base: nothing derives from
    /// <see cref="JSArray"/> today, and a subclass that did would have to make this claim for
    /// itself rather than inherit it.
    /// </para>
    /// </remarks>
    internal override bool SupportsShapeTracking => GetType() == typeof(JSArray);

    internal protected override bool HasOwnProperty(in PropertyKey key)
        => key.Type == KeyType.String && key.KeyString.Key == KeyStrings.length.Key
            || base.HasOwnProperty(in key);

    internal uint _length;
    private long indexedPrototypeVersion = -1;
    private bool indexedPrototypeSafe;

    private bool CanUseDenseElementFastPath()
    {
        if (GetType() != typeof(JSArray) || !IsExtensible() || IsSealedOrFrozen())
            return false;

        var currentVersion = JSObject.IndexedPrototypeVersion;
        if (indexedPrototypeVersion != currentVersion)
        {
            indexedPrototypeSafe = !HasIndexedPropertiesOnPrototypeChain();
            indexedPrototypeVersion = currentVersion;
        }

        ref var elements = ref GetElements(false);
        return indexedPrototypeSafe && elements.IsDense && elements.HasDefaultDescriptors;
    }

    private bool IsLengthReadOnly()
    {
        ref var ownProperties = ref GetOwnProperties(false);
        if (ownProperties.IsEmpty)
            return false;

        ref var lengthProperty = ref ownProperties.GetValue(KeyStrings.length.Key);
        return !lengthProperty.IsEmpty && lengthProperty.IsReadOnly;
    }

    public JSArray() : base((JSObject)null) { }

    public JSArray(params JSValue[] items) : this((IEnumerable<JSValue>)items) { }

    public JSArray(IElementEnumerator en) : this()
    {
        ref var elements = ref GetElements(true);
        while (en.MoveNextOrDefault(out var v, JSUndefined.Value))
            elements.Put(_length++, v);
    }

    public JSArray(IEnumerable<JSValue> items) : this()
    {
        ref var elements = ref GetElements(true);
        foreach (var item in items)
            elements.Put(_length++, item);
    }

    internal IElementEnumerator GetEntries() => new EntryEnumerator(this);

    public JSArray(uint count) : this()
    {
        AllocateElements(count);
        CreateElements(count);
        _length = count;
    }

    public override string ToString()
    {
        var sb = new StringBuilder();
        for (uint i = 0; i < _length; i++)
        {
            if (i > 0)
                sb.Append(',');
            var item = this[i];
            if (item != null && !item.IsNullOrUndefined)
                sb.Append(item);
        }
        return sb.ToString();
    }

    public override string ToDetailString() => $"[{ToString()}]";

    public override bool IsArray => true;

    // An array's indexed [[DefineOwnProperty]] is the ordinary one — only the JSValue-keyed
    // overload is specialized here, to intercept the `length` string — so an indexed write
    // with this array as a foreign receiver can go straight to the element table. Exact type
    // only: a subclass could specialize it.
    internal override bool SupportsOrdinaryIndexedWrite => GetType() == typeof(JSArray);

    internal override void UpdateArrayLengthIfNeeded(uint key)
    {
        // Array indices run 0..2^32-2; uint.MaxValue (2^32-1) is not a valid index, so it never
        // extends the length — and "key + 1" would overflow to 0, corrupting an existing length.
        if (key != uint.MaxValue && _length <= key)
            _length = key + 1;
    }

    public override void AddArrayItem(JSValue item) => Add(item);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public IEnumerable<(uint index, JSValue value)> GetArrayElements(bool withHoles = true)
    {
        var elements = GetElements();
        uint l = _length;
        for (uint i = 0; i < l; i++)
        {
            if (elements.TryGetValue(i, out var p))
            {
                yield return (i, (JSValue)p.value);
                continue;
            }
            if (withHoles)
                yield return (i, JSUndefined.Value);
        }
    }

    [JSExport("length")]
    public double ArrayLength
    {
        get => _length;
        set => SetLengthValue(CreateNumber(value), true);
    }

    public override int Length
    {
        get => (int)_length;
        set => ArrayLength = value;
    }

    // Array exotic objects expose "length" as a non-enumerable own property that
    // sits right after the integer indices in [[OwnPropertyKeys]]. Because it is
    // synthetic (not stored unless its writability changes), the base key stream
    // omits it. Inject it for non-enumerable own-key reflection
    // (Object.getOwnPropertyNames / Reflect.ownKeys / Object.getOwnPropertyDescriptors)
    // while leaving enumerable-only walks (Object.keys, for-in, JSON, spread)
    // untouched — "length" is non-enumerable. When it is already stored, the base
    // stream yields it and no injection is needed.
    public override IElementEnumerator GetAllKeys(bool showEnumerableOnly = true, bool inherited = true)
    {
        var baseKeys = base.GetAllKeys(showEnumerableOnly, inherited);
        // "length" is non-enumerable, so an enumerable-only walk (Object.keys / for-in / spread)
        // omits it. For a full own-key walk it must appear right after the integer indices and
        // before any other string key, in [[OwnPropertyKeys]] order — regardless of WHEN it was
        // materialized into the property store (Object.defineProperty(arr,"length",…) does not move
        // it to the end). The enumerator emits it at that boundary and drops the stored copy.
        if (showEnumerableOnly)
            return baseKeys;

        return new ArrayLengthKeyEnumerator(baseKeys);
    }

    // Wraps the base own-key enumerator and emits "length" at the boundary between
    // the integer-index keys and the remaining string keys (or at the end when there
    // are no further string keys), reproducing the array's [[OwnPropertyKeys]] order.
    private sealed class ArrayLengthKeyEnumerator(IElementEnumerator inner) : IElementEnumerator
    {
        private static readonly JSValue LengthKey = CreateString("length");

        private bool lengthPending = true;
        private bool hasBuffered;
        private bool bufHasValue;
        private JSValue bufValue;
        private uint bufIndex;

        private static bool IsIndexKey(JSValue key) => key.ToKey(false).Type == KeyType.UInt;

        private static bool IsLengthName(JSValue key) => !IsIndexKey(key) && key.ToString() == "length";

        private bool Advance(out bool hasValue, out JSValue value, out uint index)
        {
            if (hasBuffered)
            {
                hasBuffered = false;
                hasValue = bufHasValue;
                value = bufValue;
                index = bufIndex;
                return true;
            }

            while (inner.MoveNext(out hasValue, out value, out index))
            {
                var nonIndex = hasValue && !IsIndexKey(value);

                // The first present non-index key marks the end of the index run; surface
                // "length" before it. If that key is the stored "length", drop it (we emit
                // our own); otherwise buffer it to surface right after.
                if (lengthPending && nonIndex)
                {
                    lengthPending = false;
                    if (!IsLengthName(value))
                    {
                        bufHasValue = hasValue;
                        bufValue = value;
                        bufIndex = index;
                        hasBuffered = true;
                    }

                    hasValue = true;
                    value = LengthKey;
                    index = 0;
                    return true;
                }

                // A stored "length" key (boundary already passed) is dropped — it was emitted
                // at the index/string boundary above, never in property-store insertion order.
                if (nonIndex && IsLengthName(value))
                    continue;

                return true;
            }

            if (lengthPending)
            {
                lengthPending = false;
                hasValue = true;
                value = LengthKey;
                index = 0;
                return true;
            }

            hasValue = false;
            value = null;
            index = 0;
            return false;
        }

        public bool MoveNext(out bool hasValue, out JSValue value, out uint index)
            => Advance(out hasValue, out value, out index);

        public bool MoveNext(out JSValue value)
        {
            while (Advance(out var hasValue, out value, out _))
            {
                if (hasValue)
                    return true;
            }

            value = UndefinedValue;
            return false;
        }

        public bool MoveNextOrDefault(out JSValue value, JSValue @default)
        {
            while (Advance(out var hasValue, out value, out _))
            {
                if (hasValue)
                    return true;
            }

            value = @default;
            return false;
        }

        public JSValue NextOrDefault(JSValue @default)
        {
            while (Advance(out var hasValue, out var value, out _))
            {
                if (hasValue)
                    return value;
            }

            return @default;
        }
    }

    public override JSValue GetOwnPropertyDescriptor(JSValue name)
    {
        var key = name.ToKey(false);
        if (key.Type == KeyType.String && key.KeyString.Key == KeyStrings.length.Key)
        {
            // FromPropertyDescriptor builds the result with CreateDataPropertyOrThrow,
            // so each field (value/writable/enumerable/configurable) is itself an
            // enumerable, writable, configurable own property — otherwise the returned
            // descriptor appears empty to Object.keys/JSON.stringify/structural compares.
            var descriptor = new JSObject();
            descriptor.FastAddValue(KeyStrings.value, CreateNumber(_length), JSPropertyAttributes.EnumerableConfigurableValue);
            descriptor.FastAddValue(KeyStrings.writable, IsLengthReadOnly() ? BooleanFalse : BooleanTrue, JSPropertyAttributes.EnumerableConfigurableValue);
            descriptor.FastAddValue(KeyStrings.enumerable, BooleanFalse, JSPropertyAttributes.EnumerableConfigurableValue);
            descriptor.FastAddValue(KeyStrings.configurable, BooleanFalse, JSPropertyAttributes.EnumerableConfigurableValue);
            return descriptor;
        }

        return base.GetOwnPropertyDescriptor(name);
    }

    internal protected override JSValue GetValue(KeyString key, JSValue receiver, bool throwError = true)
    {
        if (key.Key == KeyStrings.length.Key)
            return CreateNumber(_length);

        return base.GetValue(key, receiver, throwError);
    }

    internal protected override bool SetValue(KeyString name, JSValue value, JSValue receiver, bool throwError = true)
    {
        // Array exotic objects do not override [[Set]] — it is OrdinarySet. The
        // `length` fast path applies only when writing to THIS array directly; when
        // the receiver is a different object (e.g. `Reflect.set(arr, "length", v,
        // proxy)` from a Proxy set trap, or pop/shift via a proxy), OrdinarySet must
        // redirect to the receiver's [[GetOwnProperty]] + [[DefineOwnProperty]]
        // instead of mutating this array's own length.
        if (name.Key == KeyStrings.length.Key)
        {
            if (receiver == null || ReferenceEquals(receiver, this))
                return SetLengthValue(value, throwError);

            return SetKeyStringOnReceiver(name, value, receiver, JSPropertyAttributes.EnumerableConfigurableValue, throwError);
        }

        return base.SetValue(name, value, receiver, throwError);
    }

    public override JSValue Delete(in KeyString key)
    {
        if (key.Key == KeyStrings.length.Key)
            return BooleanFalse;

        return base.Delete(key);
    }

    public void Add(JSValue item)
    {
        if (item == null)
        {
            _length++;
        }
        else
        {
            ref var elements = ref CreateElements();
            elements.Put(_length++, item);
        }
    }

    public override IElementEnumerator GetElementEnumerator()
    {
        return new ElementEnumerator(this);
    }

    // Key enumeration (Object.keys / for-in / spread of own keys) must skip
    // non-enumerable indices. Array elements are normally enumerable, but
    // Object.defineProperty can store an indexed element with enumerable:false,
    // so the raw index walk has to honour the enumerable filter here. (The base
    // override assumes specialised element walks are always enumerable, which is
    // not true for arrays.) GetElementEnumerator stays unfiltered because the
    // iterator protocol (for-of / spread) visits every index regardless.
    // Key enumeration discards the element values, so the walk is key-only: reading an
    // accessor element here ran its getter while listing keys (see JSObject's ElementEnumerator).
    internal override IElementEnumerator GetOwnIndexedElementEnumerator(bool enumerableOnly = false)
    {
        return new ElementEnumerator(this, enumerableOnly, keysOnly: true);
    }

    private struct ElementEnumerator(JSArray array, bool enumerableOnly = false, bool keysOnly = false) : IElementEnumerator
    {
        readonly bool enumerableOnly = enumerableOnly;
        readonly bool keysOnly = keysOnly;

        // Array iterators are live (CreateArrayIterator re-reads the length each
        // step): entries pushed during for-of / spread traversal must be visited,
        // and a shrink must end iteration early. Read the length dynamically
        // rather than snapshotting it at construction.
        readonly uint length => array._length;
        uint index = uint.MaxValue;

        public bool MoveNext(out JSValue value)
        {
            if ((index = (index == uint.MaxValue) ? 0 : (index + 1)) < length)
            {
                value = array[index];
                return true;
            }
            value = JSUndefined.Value;
            return false;
        }

        public bool MoveNext(out bool hasValue, out JSValue value, out uint index)
        {
            ref var elements = ref array.GetElements();
            if ((this.index = (this.index == uint.MaxValue) ? 0 : (this.index + 1)) < length)
            {
                index = this.index;
                if (elements.TryGetValue(index, out var property)
                    && (!enumerableOnly || property.IsEnumerable))
                {
                    value = property.IsEmpty
                        ? null
                        : keysOnly
                        ? JSUndefined.Value
                        : (property.IsValue
                        ? (JSValue)property.value
                        : (property.get is IJSFunction getter
                            ? getter.InvokeFunction(new Arguments(array))
                            : JSUndefined.Value));
                    hasValue = true;
                }
                else
                {
                    hasValue = false;
                    value = JSUndefined.Value;
                }
                return true;
            }
            index = 0;
            value = JSUndefined.Value;
            hasValue = false;
            return false;
        }

        public bool MoveNextOrDefault(out JSValue value, JSValue @default)
        {
            ref var elements = ref array.GetElements();
            if ((index = (index == uint.MaxValue) ? 0 : (index + 1)) < length)
            {
                if (elements.TryGetValue(index, out var property))
                {
                    value = property.IsEmpty
                        ? null
                        : (property.IsValue
                        ? (JSValue)property.value
                        : (property.get is IJSFunction getter
                            ? getter.InvokeFunction(new Arguments(array))
                            : JSUndefined.Value));
                }
                else
                {
                    value = @default;
                }
                return true;
            }
            value = @default;
            return false;
        }

        public JSValue NextOrDefault(JSValue @default)
        {
            ref var elements = ref array.GetElements();
            if ((index = (index == uint.MaxValue) ? 0 : (index + 1)) < length)
            {
                if (elements.TryGetValue(index, out var property))
                {
                    return property.IsEmpty
                        ? null
                        : (property.IsValue
                        ? (JSValue)property.value
                        : (property.get is IJSFunction getter
                            ? getter.InvokeFunction(new Arguments(array))
                            : JSUndefined.Value));
                }
                return @default;
            }
            return @default;
        }


    }

    // Appends the values of a spread element of an array literal (ECMA-262 13.2.4.1).
    public void AddRange(JSValue iterator)
    {
        ref var et = ref CreateElements();
        // var et = this.elements;
        var el = _length;
        IElementEnumerator en;
        if (iterator is JSArray ary)
        {
            // An array whose iteration is the built-in one is copied directly; nothing could tell the difference. The length
            // is read at each step, as the array iterator does: a getter among the elements may change it.
            var method = ary[SymbolIterator];
            if (ReferenceEquals(method, (JSEngine.Current as Engine.IJSExecutionContext)?.IntrinsicArrayValues)
                && Generator.JSGenerator.ArrayIteratorNextIsBuiltIn())
            {
                for (uint i = 0; i < ary._length; i++)
                    et.Put(el++, ary[i]);

                _length = el;
                return;
            }

            en = ary.GetIterableEnumerator(method);
        }
        else
        {
            en = iterator.GetIterableEnumerator();
        }

        while (en.MoveNext(out var hasValue, out var item, out var index))
        {
            if (hasValue)
            {
                et.Put(el++, item);
            }
            else
            {
                el++;
            }
        }
        _length = el;
    }

    public override bool SetValue(uint name, JSValue value, JSValue receiver, bool throwError = true)
    {
        if (_length <= name && IsLengthReadOnly())
        {
            if (throwError)
                throw JSEngine.NewTypeError("Cannot modify property length");

            return false;
        }

        if (base.SetValue(name, value, receiver, throwError))
        {
            // uint.MaxValue (2^32-1) is not a valid array index, so it never extends the length;
            // "name + 1" would otherwise overflow to 0 and corrupt an existing length.
            if (name != uint.MaxValue && _length <= name && !GetInternalProperty(name, false).IsEmpty)
            {
                _length = name + 1;
            }
            return true;
        }
        return false;
    }

    public override JSValue DefineProperty(JSValue key, JSObject propertyDescription)
    {
        var propertyKey = key.ToKey();
        if (propertyKey.Type == KeyType.String && propertyKey.KeyString.Key == KeyStrings.length.Key)
            return DefineLengthProperty(propertyDescription);

        if (propertyKey.Type == KeyType.UInt)
            return DefineIndexProperty(propertyKey.Index, propertyDescription);

        return base.DefineProperty(key, propertyDescription);
    }

    private JSValue DefineIndexProperty(uint index, JSObject propertyDescription)
    {
        // Adding an index at or beyond a non-writable length fails the
        // [[DefineOwnProperty]] predicate — return false (Object.defineProperty's
        // OrThrow caller converts it to a TypeError; Reflect.defineProperty returns it).
        if (index >= _length && IsLengthReadOnly())
            return BooleanFalse;

        var result = base.DefineProperty(index, propertyDescription);
        if (_length <= index)
            _length = index + 1;

        return result;
    }

    private JSValue DefineLengthProperty(JSObject propertyDescription)
    {
        var hasValue = !propertyDescription.GetInternalProperty(KeyStrings.value, false).IsEmpty;
        var hasWritable = !propertyDescription.GetInternalProperty(KeyStrings.writable, false).IsEmpty;
        var hasConfigurable = !propertyDescription.GetInternalProperty(KeyStrings.configurable, false).IsEmpty;
        var hasEnumerable = !propertyDescription.GetInternalProperty(KeyStrings.enumerable, false).IsEmpty;
        var hasGet = !propertyDescription.GetInternalProperty(KeyStrings.get, false).IsEmpty;
        var hasSet = !propertyDescription.GetInternalProperty(KeyStrings.set, false).IsEmpty;

        // ArraySetLength steps 3-5: when a [[Value]] is supplied it is coerced with ToUint32
        // and then ToNumber — BOTH observable for an object value, in that order — before any
        // descriptor invariant is checked. A value whose two coercions disagree (-1, NaN,
        // ≥ 2**32, …) is a RangeError, thrown even when "length" is non-writable; and a
        // coercion that itself flips "length" to non-writable is still observed (writability
        // is re-read afterwards).
        uint newLength = 0;
        if (hasValue)
        {
            var valueSlot = propertyDescription[KeyStrings.value];
            newLength = valueSlot.UIntValue;            // ToNumber #1, then ToUint32
            if (newLength != valueSlot.DoubleValue)     // ToNumber #2
                throw JSEngine.NewRangeError("Invalid array length");
        }

        // [[DefineOwnProperty]] is a predicate: an invariant violation returns false (the
        // OrThrow caller, e.g. Object.defineProperty, turns that into a throw; Reflect's
        // variant surfaces it as `false`). "length" is a non-configurable, non-enumerable
        // data property, so reject a descriptor that would make it configurable or
        // enumerable, or convert it to an accessor — the supplied getter is never invoked.
        if ((hasConfigurable && propertyDescription[KeyStrings.configurable].BooleanValue)
            || (hasEnumerable && propertyDescription[KeyStrings.enumerable].BooleanValue)
            || hasGet || hasSet)
        {
            return BooleanFalse;
        }

        // Read writability AFTER the value coercion (which may have changed it); an absent
        // [[Writable]] leaves the current writability unchanged.
        var currentWritable = !IsLengthReadOnly();
        bool? requestedWritable = hasWritable ? propertyDescription[KeyStrings.writable].BooleanValue : null;

        if (!hasValue)
        {
            // Only a writability change remains. Re-enabling a non-writable (hence
            // non-configurable) length is forbidden; otherwise apply the request.
            if (requestedWritable is bool w)
            {
                if (!currentWritable && w)
                    return BooleanFalse;
                SetLengthWritable(w);
            }
            return JSUndefined.Value;
        }

        var oldLength = _length;

        if (newLength >= oldLength)
        {
            // Growing or unchanged: a non-writable length rejects a changed value or an
            // attempt to set [[Writable]] back to true; an unchanged value is a no-op.
            if (!currentWritable && (newLength != oldLength || requestedWritable == true))
                return BooleanFalse;

            _length = newLength;
            SetLengthWritable(requestedWritable ?? currentWritable);
            return JSUndefined.Value;
        }

        if (!currentWritable)
            return BooleanFalse;

        var newWritable = requestedWritable ?? true;
        ref var elements = ref GetElements();

        // ArraySetLength deletes from the top and halts at the first non-configurable
        // element, so either strategy below walks high→low. Which one is cheap depends
        // entirely on the array:
        //
        //  * walking [newLength, oldLength) costs one probe per index in the range, and
        //    would loop billions of times shrinking a huge SPARSE length (2**32-1 back
        //    to 2) — the case the collect-and-sort path below was written for;
        //  * collecting the stored indices costs a full scan of the element table plus a
        //    sort, which is ruinous when the range is tiny and the array is large. Every
        //    `pop()` shrinks the length by exactly one, so paying a scan-and-sort of the
        //    whole table per call made `while (a.length) a.pop()` quadratic: popping
        //    200 000 elements took over seven minutes.
        //
        // Pick the smaller side. `removedRange` is computed in 64-bit because the range
        // can span the whole uint domain.
        var removedRange = (long)oldLength - newLength;
        if (removedRange <= elements.Count)
        {
            for (var index = oldLength; index > newLength;)
            {
                index--;
                if (!elements.TryGetValue(index, out var rangeProperty))
                    continue;

                if (!rangeProperty.IsConfigurable)
                {
                    _length = index + 1;
                    SetLengthWritable(newWritable);
                    return BooleanFalse;
                }

                elements.RemoveAt(index);
            }

            _length = newLength;
            SetLengthWritable(newWritable);
            return JSUndefined.Value;
        }

        var doomed = new List<uint>();
        foreach (var (key, _) in elements.StoredValues())
        {
            if (key >= newLength && key < oldLength)
                doomed.Add(key);
        }

        doomed.Sort();
        for (var i = doomed.Count - 1; i >= 0; i--)
        {
            var actualIndex = doomed[i];
            if (elements.TryGetValue(actualIndex, out var property) && !property.IsConfigurable)
            {
                _length = actualIndex + 1;
                SetLengthWritable(newWritable);
                return BooleanFalse;
            }

            elements.RemoveAt(actualIndex);
        }

        _length = newLength;
        SetLengthWritable(newWritable);
        return JSUndefined.Value;
    }

    private bool SetLengthValue(JSValue value, bool throwError)
    {
        // [[Set]] of "length" checks the existing property's writability BEFORE coercing the
        // assigned value (OrdinarySetWithOwnDescriptor): assigning to an already non-writable
        // length fails without invoking the value's valueOf/@@toPrimitive at all. A merely
        // non-extensible array (Object.preventExtensions) keeps a writable length, so that
        // still succeeds. The value coercion (and its RangeError) then happens once, inside
        // DefineLengthProperty (ArraySetLength), via ToUint32 + ToNumber.
        if (IsLengthReadOnly())
        {
            if (throwError)
                throw JSEngine.NewTypeError("Cannot modify property length");

            return false;
        }

        var propertyDescription = new JSObject();
        propertyDescription.FastAddValue(KeyStrings.value, value, JSPropertyAttributes.EnumerableConfigurableValue);

        try
        {
            var result = DefineLengthProperty(propertyDescription);
            if (result.IsBoolean && !result.BooleanValue)
            {
                if (throwError)
                    throw JSEngine.NewTypeError("Cannot redefine array length");

                return false;
            }

            return true;
        }
        catch (JSException ex) when (!throwError && ex.Error is JSTypeError)
        {
            return false;
        }
    }

    /// <summary>
    /// Records the <c>length</c> descriptor, but only when it has something to say.
    /// </summary>
    /// <remarks>
    /// A writable <c>length</c> needs no descriptor at all. <see cref="IsLengthReadOnly"/> reads
    /// an <em>absent</em> entry as writable — the default — and the stored value is never read
    /// back, because <see cref="GetOwnPropertyDescriptor"/> builds it from <c>_length</c>. So for
    /// the overwhelmingly common case the entry was pure write-only bookkeeping.
    /// <para>
    /// Writing it anyway was expensive out of all proportion. <c>GetOwnProperties()</c> hands out
    /// a mutable trie ref, which <em>abandons the object's shape</em> — permanently, into
    /// dictionary mode — and this method is on the grow path, so <c>push</c>, <c>pop</c> and
    /// <c>concat</c> each cost an array its shape on first use. Measured on Octane, DeltaBlue
    /// took 2 507 dictionary fallbacks this way against Richards's 1, and its read cache hit
    /// rate sat at 66% against Richards's 87%. It is also the exact invariant this class's
    /// <c>SupportsShapeTracking</c> says it earns by <em>not</em> writing a named property of its
    /// own with a bare <c>Put</c> — <c>length</c> was the one place that did.
    /// </para>
    /// <para>
    /// The non-writable case still writes, and so does a re-write of an entry that already
    /// exists, so nothing that ever recorded a descriptor stops maintaining it. See
    /// docs/performance-roadmap.md item 2-2 and phase 2's exit criterion.
    /// </para>
    /// </remarks>
    private void SetLengthWritable(bool writable)
    {
        if (writable && !HasStoredLengthDescriptor())
            return;

        var attributes = writable ? JSPropertyAttributes.Value : JSPropertyAttributes.ReadonlyValue;
        GetOwnProperties().Put(KeyStrings.length.Key) = new JSProperty(KeyStrings.length, CreateNumber(_length), attributes);
    }

    /// <summary>Whether a <c>length</c> descriptor has ever been recorded in the trie.</summary>
    /// <remarks>Read-only access (<c>create: false</c>), so asking does not abandon the shape.</remarks>
    private bool HasStoredLengthDescriptor()
    {
        ref var ownProperties = ref GetOwnProperties(false);
        return !ownProperties.IsEmpty && !ownProperties.GetValue(KeyStrings.length.Key).IsEmpty;
    }
}


struct EntryEnumerator(JSArray typedArray) : IElementEnumerator
{
    private int index = -1;

    public bool MoveNext(out bool hasValue, out JSValue value, out uint index)
    {
        if (++this.index < typedArray.Length)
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

    public bool MoveNext(out JSValue value)
    {
        if (++index < typedArray.Length)
        {
            value = new JSArray(new JSNumber(index), typedArray[(uint)index]);
            return true;
        }

        value = JSUndefined.Value;
        return false;
    }

    public bool MoveNextOrDefault(out JSValue value, JSValue @default)
    {
        if (++index < typedArray.Length)
        {
            value = new JSArray(new JSNumber(index), typedArray[(uint)index]);
            return true;
        }

        value = @default;
        return false;
    }

    public JSValue NextOrDefault(JSValue @default)
    {
        if (++index < typedArray.Length)
        {
            return new JSArray(new JSNumber(index), typedArray[(uint)index]);
        }
        return @default;
    }
}
