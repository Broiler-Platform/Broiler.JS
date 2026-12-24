using Broiler.JavaScript.Storage;

namespace Broiler.JavaScript.Runtime;

/// <summary>
/// JSPrimitive class does not hold prototype, prototype is only resolved from
/// current context when requested
/// 
/// Boolean, Number, Integer are derived from JSPrimitive
/// </summary>
public abstract class JSPrimitive: JSValue
{
    /// <summary>The wrapper prototype that the current realm has for this value, or null.</summary>
    /// <remarks>
    /// Resolved anew for every lookup and never kept in the value. The process shares its symbols, booleans and
    /// small numbers between all realms, so a prototype kept in one of them would answer for the wrong realm, and
    /// would hold its own realm in memory after that was closed: a symbol for as long as the process runs.
    /// </remarks>
    internal protected IJSPrototype ResolvePrototype()
    {
        if (GetPrototype() is not JSObject prototype)
            return null;

        prototype.MarkUsedAsPrototype();
        return prototype.PrototypeObject;
    }

    protected abstract JSValue GetPrototype();

    protected JSPrimitive() : base(null)
    {

    }

    protected JSPrimitive(JSValue prototype): base(prototype)
    {

    }

    public override JSValue this[IJSSymbol symbol] {
        get => GetValue(symbol, this);
        set
        {
            if (!SetValue(symbol, value, this, IsStrictModeEnabled?.Invoke() == true))
                ThrowOnStrictPrimitiveAssignment(symbol);
        }
    }

    public override JSValue this[KeyString name]
    {
        // A subclass override (e.g. JSString's own "length"/index) takes precedence.
        get => GetValue(name, this);
        set
        {
            if (!SetValue(name, value, this, IsStrictModeEnabled?.Invoke() == true))
                ThrowOnStrictPrimitiveAssignment(name);
        }
    }

    // OrdinarySet on a primitive: walk the wrapper prototype chain for an inherited
    // accessor's setter (invoked with this primitive as the receiver) or an exotic [[Set]].
    // A data property — or no property — cannot be created on a primitive, so this returns
    // false and the indexer setters above fall back to the no-op (non-strict) /
    // strict-throw behaviour.
    internal protected override bool SetValue(KeyString key, JSValue value, JSValue receiver, bool throwError = true)
        => ResolvePrototype()?.Object is JSObject prototype && prototype.SetValue(key, value, receiver ?? this, throwError);

    internal protected override bool SetValue(IJSSymbol key, JSValue value, JSValue receiver, bool throwError = true)
        => ResolvePrototype()?.Object is JSObject prototype && prototype.SetValue(key, value, receiver ?? this, throwError);

    public override bool SetValue(uint key, JSValue value, JSValue receiver, bool throwError = true)
        => ResolvePrototype()?.Object is JSObject prototype && prototype.SetValue(key, value, receiver ?? this, throwError);

    // OrdinaryGet with the primitive as the receiver: walk the wrapper prototype chain
    // through each object's [[Get]] (rather than flattening it into a single
    // internal-property lookup) so an inherited accessor's getter — and a Proxy in the
    // chain — is invoked with this primitive as its this/receiver value.
    internal protected override JSValue GetValue(KeyString key, JSValue receiver, bool throwError = true)
    {
        // A private member access on a primitive is a brand-check TypeError:
        // ToObject would create a fresh wrapper that has no private fields.
        if (JSObject.IsPrivateName(in key))
            JSObject.ThrowMissingPrivateMember(in key, reading: true);

        return ResolvePrototype()?.Object.GetValue(key, receiver ?? this, throwError) ?? UndefinedValue;
    }

    internal protected override JSValue GetValue(IJSSymbol key, JSValue receiver, bool throwError = true)
        => ResolvePrototype()?.Object.GetValue(key, receiver ?? this, throwError) ?? UndefinedValue;

    public override JSValue GetValue(uint key, JSValue receiver, bool throwError = true)
        => ResolvePrototype()?.Object.GetValue(key, receiver ?? this, throwError) ?? UndefinedValue;

    internal override JSFunctionDelegate GetMethod(in KeyString key) => ResolvePrototype()?.GetMethod(key);

    public override JSValue GetPrototypeOf() => ResolvePrototype()?.Object ?? NullValue;

    // Iterating a primitive (e.g. `[...true]`, `yield* 0`, `new Map(0)`) follows
    // the same @@iterator protocol as objects: the method is looked up on the
    // wrapper prototype (e.g. Number.prototype[Symbol.iterator]) and called with
    // the primitive as the receiver. Primitives are not iterable by default, but
    // become so if a Symbol.iterator is installed on their prototype. JSString
    // keeps its dedicated code-point enumerator by overriding this.
    public override IElementEnumerator GetIterableEnumerator()
    {
        var iterator = this[SymbolIterator];
        if (iterator.IsNullOrUndefined)
            throw NewTypeError(JSException.NotIterable(this));

        if (!iterator.IsFunction)
            throw NewTypeError("@@iterator is not a function");

        var iteratorResult = iterator.InvokeFunction(new Arguments(this));
        if (!iteratorResult.IsObject)
            throw NewTypeError("@@iterator result is not an object");

        return new JSIterator(iteratorResult);
    }
}
