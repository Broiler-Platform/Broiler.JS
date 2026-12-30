using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.BuiltIns.Symbol;
using Broiler.JavaScript.LinqExpressions.LinqExpressions;
using Broiler.JavaScript.LinqExpressions.LinqExpressions.GeneratorsV2;
using Broiler.JavaScript.Runtime;
using System.Runtime.CompilerServices;

namespace Broiler.JavaScript.BuiltIns.Function;

public class JSGeneratorFunctionV2 : JSFunction
{
    private sealed class PrototypeCache
    {
        public JSObject GeneratorFunctionPrototype;
        public JSObject AsyncGeneratorFunctionPrototype;
        public JSObject AsyncGeneratorPrototype;
    }

    private static readonly ConditionalWeakTable<object, PrototypeCache> PrototypeCaches = [];
    private static readonly object PrototypeCacheFallback = new();

    readonly JSGeneratorDelegateV2 @delegate;
    readonly bool asyncGenerator;
    readonly bool primeOnInvoke;

    private static JSObject CreateGeneratorFunctionPrototype(bool asyncGenerator)
    {
        var prototype = new JSObject();
        var functionPrototype = (Engine.Core.JSEngine.Current as Engine.IJSExecutionContext)?.FunctionPrototype;
        if (functionPrototype != null)
            prototype.BasePrototypeObject = functionPrototype;

        var constructorName = asyncGenerator ? "AsyncGeneratorFunction" : "GeneratorFunction";
        var constructor = (JSFunction)CreateFunction((in Arguments a) =>
        {
            var created = CreateDynamicFunction(in a, asyncGenerator ? "async function*" : "function*");
            if (created is JSFunction function)
                function.prototype = null;

            return created;
        }, constructorName, $"function {constructorName}() {{ [native code] }}", 1, createPrototype: false);
        constructor.FastAddValue(KeyStrings.prototype, prototype, JSPropertyAttributes.ReadonlyValue);
        constructor.prototype = prototype;
        // §27.3.2 / §27.4.2: %GeneratorFunction%.[[Prototype]] and
        // %AsyncGeneratorFunction%.[[Prototype]] are the intrinsic %Function% (the
        // Function constructor), so both are subclasses of Function.
        // The intrinsic, not `Function.prototype.constructor`, which guest code may replace.
        if (Intrinsics.Constructor(KeyStrings.Function) is JSObject functionConstructor)
            constructor.BasePrototypeObject = functionConstructor;
        // §27.3.3.2 / §27.4.3.2: the .prototype.constructor property is non-writable
        // (attributes { writable: false, enumerable: false, configurable: true }).
        prototype.FastAddValue(KeyStrings.constructor, constructor, JSPropertyAttributes.ConfigurableReadonlyValue);

        var generatorPrototype = GetGeneratorPrototype(asyncGenerator);
        if (generatorPrototype != null)
        {
            prototype.FastAddValue(KeyStrings.prototype, generatorPrototype, JSPropertyAttributes.ConfigurableReadonlyValue);
            generatorPrototype.FastAddValue(KeyStrings.constructor, prototype, JSPropertyAttributes.ConfigurableReadonlyValue);
        }

        // §27.3.3.2 / §27.4.3.2: GeneratorFunction.prototype[@@toStringTag] / AsyncGeneratorFunction.prototype[@@toStringTag]
        prototype.FastAddValue((IJSSymbol)JSSymbol.toStringTag, CreateString(constructorName), JSPropertyAttributes.ConfigurableReadonlyValue);

        return prototype;
    }

    private static readonly KeyString GeneratorKey = KeyStrings.GetOrCreate("Generator");

    // %GeneratorFunction.prototype.prototype% (§27.5.1), recorded as the realm's intrinsic when
    // its class was created — never the prototype of whatever the (non-standard) global
    // `Generator` binding holds now, which guest code may replace or delete.
    private static JSObject GetGeneratorPrototype(bool asyncGenerator)
    {
        if (Intrinsics.Prototype(GeneratorKey) is not JSObject generatorPrototype)
            return null;

        if (!asyncGenerator)
            return generatorPrototype;

        var cacheKey = Engine.Core.JSEngine.Current as object ?? PrototypeCacheFallback;
        var cache = PrototypeCaches.GetOrCreateValue(cacheKey);
        if (cache.AsyncGeneratorPrototype != null)
            return cache.AsyncGeneratorPrototype;

        // §27.4.1: %AsyncGeneratorPrototype%.[[Prototype]] is %AsyncIteratorPrototype% —
        // NOT the sync %IteratorPrototype%. Building it here ensures
        // `getPrototypeOf(getPrototypeOf(asyncGen.prototype))` is %AsyncIteratorPrototype%
        // and exposes its @@asyncIterator / @@asyncDispose as OWN properties.
        var asyncGeneratorPrototype = new JSObject
        {
            BasePrototypeObject = CreateAsyncIteratorPrototype()
        };

        AddAsyncGeneratorMethod(generatorPrototype, asyncGeneratorPrototype, KeyStrings.next, "next");
        AddAsyncGeneratorMethod(generatorPrototype, asyncGeneratorPrototype, KeyStrings.GetOrCreate("return"), "return");
        AddAsyncGeneratorMethod(generatorPrototype, asyncGeneratorPrototype, KeyStrings.GetOrCreate("throw"), "throw");

        asyncGeneratorPrototype.FastAddValue((IJSSymbol)JSSymbol.toStringTag, CreateString("AsyncGenerator"), JSPropertyAttributes.ConfigurableReadonlyValue);
        return cache.AsyncGeneratorPrototype = asyncGeneratorPrototype;
    }

    // %AsyncIteratorPrototype% (§27.1.3): a distinct object inheriting %Object.prototype%
    // with own @@asyncIterator (returns this) and — for explicit-resource-management —
    // @@asyncDispose, both { writable: true, enumerable: false, configurable: true }.
    private static JSObject CreateAsyncIteratorPrototype()
    {
        var asyncIteratorPrototype = new JSObject();

        asyncIteratorPrototype.FastAddValue(
            (IJSSymbol)JSSymbol.asyncIterator,
            CreateFunction(static (in Arguments a) => a.This,
                "[Symbol.asyncIterator]", "function [Symbol.asyncIterator]() { [native code] }", 0, createPrototype: false),
            JSPropertyAttributes.ConfigurableValue);

        // %AsyncIteratorPrototype% [ @@asyncDispose ] (): closes the async iterator via its
        // `return` method, returning a promise that settles as what `return` gives does, with undefined
        // for its value.
        asyncIteratorPrototype.FastAddValue(
            (IJSSymbol)JSSymbol.asyncDispose,
            CreateFunction(static (in Arguments a) =>
            {
                var iterator = a.This;
                return new Broiler.JavaScript.BuiltIns.Promise.JSPromise((resolve, reject) =>
                {
                    try
                    {
                        var ret = iterator[KeyStrings.GetOrCreate("return")]; // GetMethod(O, "return")
                        if (ret.IsNullOrUndefined) { resolve(JSUndefined.Value); return; }
                        if (!ret.IsFunction)
                            throw Engine.Core.JSEngine.NewTypeError("AsyncIterator.prototype[Symbol.asyncDispose]: return is not a function");
                        var result = ret.InvokeFunction(new Arguments(iterator, JSUndefined.Value));
                        Broiler.JavaScript.BuiltIns.Promise.JSPromise.PromiseResolveIntrinsic(result).AwaitReaction(
                            _ => resolve(JSUndefined.Value), reject, System.Threading.SynchronizationContext.Current);
                    }
                    catch (System.Exception ex) { reject(JSException.JSErrorFrom(ex)); }
                });
            }, "[Symbol.asyncDispose]", "function [Symbol.asyncDispose]() { [native code] }", 0, createPrototype: false),
            JSPropertyAttributes.ConfigurableValue);

        return asyncIteratorPrototype;
    }

    /// <summary>
    /// Adds an %AsyncGeneratorPrototype% method (next/return/throw) that always
    /// returns a promise.  Per §27.6.1.2-4, AsyncGeneratorValidate runs *after*
    /// the promise capability is created, so a receiver that is not an async
    /// generator must produce a rejected promise rather than a synchronous throw.
    /// When the receiver is a genuine async generator we delegate to the shared
    /// %GeneratorPrototype% method (JSGenerator already wraps its result in a
    /// promise for async generators).
    /// </summary>
    private static void AddAsyncGeneratorMethod(JSObject source, JSObject target, KeyString key, string name)
    {
        if (source[key] is not JSFunction inner)
            return;

        JSValue Method(in Arguments a)
        {
            if (a.This is Generator.JSGenerator generator && generator.IsAsyncGenerator)
                return inner.InvokeFunction(in a);

            var error = Engine.Core.JSEngine.NewTypeError(
                $"AsyncGenerator.prototype.{name} called on incompatible receiver");
            return Engine.Core.JSEngine.CreateResolvedOrRejectedPromise(JSException.ErrorFrom(error), false);
        }

        target.FastAddValue(key, CreateFunction(Method, name, null, 1, createPrototype: false), JSPropertyAttributes.ConfigurableValue);
    }

    internal static JSObject GetGeneratorFunctionPrototype(bool asyncGenerator)
    {
        var cacheKey = Engine.Core.JSEngine.Current as object ?? PrototypeCacheFallback;
        var cache = PrototypeCaches.GetOrCreateValue(cacheKey);
        ref var prototype = ref asyncGenerator
            ? ref cache.AsyncGeneratorFunctionPrototype
            : ref cache.GeneratorFunctionPrototype;

        return prototype ??= CreateGeneratorFunctionPrototype(asyncGenerator);
    }

    public JSGeneratorFunctionV2(JSGeneratorDelegateV2 @delegate, in StringSpan name, in StringSpan code, int length = 0, bool asyncGenerator = false, bool primeOnInvoke = false, bool coerceThis = true) : base(null, name, code, length)
    {
        this.@delegate = @delegate;
        this.asyncGenerator = asyncGenerator;
        this.primeOnInvoke = primeOnInvoke;

        // §27.3.4 / §27.4.4: The .prototype property of each generator
        // function is a new ordinary object whose [[Prototype]] is
        // %GeneratorPrototype% (or %AsyncGeneratorPrototype%).
        // Save the prototype object created by the base constructor before
        // nulling the field so IsConstructor returns false.
        var protoObj = prototype;
        if (protoObj != null)
        {
            protoObj.Delete(KeyStrings.constructor);
            var generatorPrototype = GetGeneratorPrototype(asyncGenerator);
            if (generatorPrototype != null)
                protoObj.BasePrototypeObject = generatorPrototype;
            GetOwnProperties().Put(KeyStrings.prototype, protoObj, JSPropertyAttributes.Value);
        }
        prototype = null;

        // A non-strict generator coerces an undefined/null `this` to the global object on
        // invocation (OrdinaryCallBindThis for a sloppy function); a strict generator must
        // leave `this` untouched (e.g. `({ *m(){ "use strict"; } }).m()` sees `this` ===
        // undefined). The compiler passes coerceThis = !isStrictFunction, mirroring the
        // ordinary-function handling (EnableNonStrictThis / EnableStrictMode).
        CoerceThisOnInvoke = coerceThis;
        f = InvokeFunction;
        BasePrototypeObject = GetGeneratorFunctionPrototype(asyncGenerator);
    }

    public override JSValue InvokeFunction(in Arguments a)
    {
        using var realmScope = EnterRealm();
        var args = CoerceThisOnInvoke
            ? a.OverrideThis(CoerceNonStrictThis(a.This))
            : a;

        var generator = JSGeneratorBuilder.CreateFromClrV2(new ClrGeneratorV2(this, @delegate, args, asyncGenerator, IsStrictMode));

        // Priming runs FunctionDeclarationInstantiation (and so the default-parameter
        // initializers) and suspends the body at its start. Per §27.4.10/§27.5.3.x
        // EvaluateBody, this happens BEFORE the generator object is created from
        // OrdinaryCreateFromConstructor — so the `.prototype` lookup that fixes the
        // generator's [[Prototype]] must observe any reassignment a parameter initializer
        // made (e.g. `function* g(a = (g.prototype = null)) {}`). Hence prime first, then
        // bind the prototype.
        if (primeOnInvoke && generator is IJSGenerator jsGenerator)
            jsGenerator.MoveNext(JSUndefined.Value, out _);

        // §27.5.3.x / §27.4.3.x: the generator object is created via
        // OrdinaryCreateFromConstructor(functionObject, "%(Async)GeneratorPrototype%"), whose
        // [[Prototype]] is Get(functionObject, "prototype") — this function's OWN .prototype, falling
        // back (per GetPrototypeFromConstructor) to the intrinsic %GeneratorPrototype% (sync) or
        // %AsyncGeneratorPrototype% (async) when that is not an object. When .prototype is not an
        // object both sync and async generators must use the matching intrinsic; the async builder
        // already wires the default fn.prototype chain, so the object case is only rebound for sync.
        if (generator is JSObject genObject)
        {
            if (this[KeyStrings.prototype] is JSObject ownPrototype)
            {
                // Both sync and async generator objects take their function's OWN
                // .prototype as [[Prototype]] (an ordinary object whose own
                // [[Prototype]] is the matching %(Async)GeneratorPrototype% intrinsic,
                // wired in this type's constructor). Binding the async case too keeps
                // sync and async chains distinct so the sync %GeneratorPrototype% can
                // inherit %IteratorPrototype% while async generators reach
                // %AsyncIteratorPrototype% (and its @@asyncIterator) through their own
                // %AsyncGeneratorPrototype%.
                genObject.BasePrototypeObject = ownPrototype;
            }
            else
                genObject.BasePrototypeObject = GetGeneratorPrototype(asyncGenerator);
        }

        return generator;
    }

    public override JSValue CreateInstance(in Arguments a)
        => throw Engine.Core.JSEngine.NewTypeError($"{name} is not a constructor");
}
