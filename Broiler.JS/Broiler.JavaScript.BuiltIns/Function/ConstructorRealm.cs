using Broiler.JavaScript.BuiltIns.Class;
using Broiler.JavaScript.BuiltIns.Proxy;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.BuiltIns.Function;

/// <summary>
/// The realm of a constructor, and the prototype an object it creates gets from that realm (ECMA-262 7.3.25
/// GetFunctionRealm and 10.1.14 GetPrototypeFromConstructor).
/// </summary>
internal static class ConstructorRealm
{
    /// <summary>
    /// The realm of <paramref name="constructor"/>: a bound function's is its target's and a proxy's its target's, a revoked
    /// proxy throwing a TypeError; the current realm for any other object.
    /// </summary>
    internal static JSContext Of(JSValue constructor)
    {
        while (true)
        {
            switch (constructor)
            {
                case JSProxy proxy:
                    constructor = proxy.RequireTarget();
                    break;
                case JSFunction { BoundTargetFunction: JSObject target }:
                    constructor = target;
                    break;
                case JSFunction function:
                    return function.Realm;
                default:
                    return JSEngine.Current as JSContext;
            }
        }
    }

    /// <summary>
    /// The prototype of an object that <paramref name="constructor"/> creates for <paramref name="newTarget"/>, whose
    /// <c>prototype</c> is no object: in the realm of <paramref name="newTarget"/>, the counterpart of the built-in
    /// constructor's own prototype, or %Object.prototype% where the constructor is a script's function.
    /// </summary>
    internal static JSObject DefaultPrototype(JSFunction constructor, JSValue newTarget)
    {
        var realm = Of(newTarget);

        // A derived class creates its object in the constructor its super calls reach.
        while (constructor is JSClass { hasHeritage: true } && constructor.GetPrototypeOf() is JSFunction super)
            constructor = super;

        if (constructor.IsOrdinaryUserFunction || constructor is JSClass)
            return realm?.ObjectPrototype;

        var prototype = constructor.prototype;
        var home = constructor.Realm;
        return realm == null || home == null || ReferenceEquals(realm, home) || prototype == null
            ? prototype
            : Counterpart(home, realm, prototype) ?? prototype;
    }

    // What `prototype`, an intrinsic of `home`, is in `realm`; null for one that is no intrinsic, a host class's.
    private static JSObject Counterpart(JSContext home, JSContext realm, JSObject prototype)
    {
        if (ReferenceEquals(prototype, home.ObjectPrototype))
            return realm.ObjectPrototype;

        if (ReferenceEquals(prototype, home.FunctionPrototype))
            return realm.FunctionPrototype;

        if (home.TryGetIntrinsicName(prototype, out var name))
        {
            using (JSEngine.EnterContext(realm))
                return Intrinsics.NamedPrototype(name);
        }

        if (ReferenceEquals(prototype, home.AsyncFunctionPrototype))
        {
            using (JSEngine.EnterContext(realm))
                return JSAsyncFunction.GetOrCreateAsyncFunctionPrototype();
        }

        foreach (var isAsync in (System.ReadOnlySpan<bool>)[false, true])
        {
            JSObject own;
            using (JSEngine.EnterContext(home))
                own = JSGeneratorFunctionV2.GetGeneratorFunctionPrototype(isAsync);

            if (ReferenceEquals(prototype, own))
            {
                using (JSEngine.EnterContext(realm))
                    return JSGeneratorFunctionV2.GetGeneratorFunctionPrototype(isAsync);
            }
        }

        return null;
    }
}
