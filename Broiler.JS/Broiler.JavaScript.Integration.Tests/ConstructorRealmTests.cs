using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Storage;

namespace Broiler.JavaScript.Integration.Tests;

// GetPrototypeFromConstructor (ECMA-262 10.1.14): where the new target's `prototype` is no object, the created object gets the
// default prototype of the new target's realm, not the constructor's (test262's proto-from-ctor-realm tests). In the scripts,
// `other` is another realm's global object, and nulled(realm) a function of that realm whose `prototype` is null.
public class ConstructorRealmTests
{
    private static string Eval(string expression)
    {
        using var other = new JSContext();
        using var main = new JSContext();
        main[KeyStrings.GetOrCreate("other")] = other;
        return main.Eval("""
            function nulled(realm) { var f = new realm.Function(); f.prototype = null; return f; }
            function protoOf(constructor, newTarget, ...args) {
                return Object.getPrototypeOf(Reflect.construct(constructor, args, newTarget));
            }
            """ + "String(" + expression + ");").ToString();
    }

    [Theory]
    [InlineData("Object")]
    [InlineData("Function")]
    [InlineData("Array")]
    [InlineData("Map")]
    [InlineData("Date")]
    [InlineData("RegExp")]
    [InlineData("Error")]
    [InlineData("TypeError")]
    [InlineData("AggregateError", "[]")]
    [InlineData("Number")]
    [InlineData("ArrayBuffer")]
    [InlineData("Uint8Array")]
    [InlineData("Promise", "() => {}")]
    [InlineData("DataView", "new ArrayBuffer(1)")]
    [InlineData("Intl.Collator")]
    [InlineData("Temporal.Duration")]
    public void BuiltInTakesTheDefaultOfTheNewTargetsRealm(string constructor, string argument = "")
    {
        var arguments = argument.Length == 0 ? "" : ", " + argument;
        Assert.Equal("true", Eval($"protoOf({constructor}, nulled(other){arguments}) === other.{constructor}.prototype"));
        Assert.Equal("true", Eval($"protoOf(other.{constructor}, nulled(globalThis){arguments}) === {constructor}.prototype"));
        Assert.Equal("true", Eval($"protoOf({constructor}, nulled(globalThis){arguments}) === {constructor}.prototype"));
    }

    [Theory]
    [InlineData("(function* () {})")]
    [InlineData("(async function* () {})")]
    [InlineData("(async function () {})")]
    public void FunctionConstructorsDoToo(string function)
        => Assert.Equal("true", Eval($"protoOf({function}.constructor, nulled(other)) === other.eval('{function}').constructor.prototype"));

    // A script's function or class creates an ordinary object, and a derived class what its base constructor does.
    [Theory]
    [InlineData("protoOf(function () {}, nulled(other)) === other.Object.prototype")]
    [InlineData("protoOf(function () {}, nulled(globalThis)) === Object.prototype")]
    [InlineData("protoOf(class {}, nulled(other)) === other.Object.prototype")]
    [InlineData("protoOf(class { constructor() {} }, nulled(globalThis)) === Object.prototype")]
    [InlineData("protoOf(class extends (class extends Map {}) {}, nulled(other)) === other.Map.prototype")]
    [InlineData("protoOf(class extends Map { constructor() { super(); } }, nulled(other)) === other.Map.prototype")]
    public void ScriptsConstructorsTakeTheirBasesDefault(string expression)
        => Assert.Equal("true", Eval(expression));

    // GetFunctionRealm (7.3.25) looks through bound functions and proxies.
    [Theory]
    [InlineData("protoOf(Map, nulled(other).bind().bind()) === other.Map.prototype")]
    [InlineData("protoOf(Map, new Proxy(nulled(other), {})) === other.Map.prototype")]
    [InlineData("protoOf(Map, new Proxy(nulled(other).bind(), {})) === other.Map.prototype")]
    [InlineData("protoOf(Map, new other.Proxy(nulled(globalThis), {})) === Map.prototype")]
    public void RealmOfABoundFunctionOrProxyIsItsTargets(string expression)
        => Assert.Equal("true", Eval(expression));

    [Fact]
    public void ProxyThatItsPrototypeGetterRevokesThrows()
        => Assert.Equal("TypeError", Eval("""
            (() => {
                var p = Proxy.revocable(function () {}, { get(t, k) { if (k === 'prototype') p.revoke(); return null; } });
                try { protoOf(Map, p.proxy); } catch (e) { return e.name; }
            })()
            """));

    // The intrinsic is found whatever scripts did to the other realm's bindings.
    [Fact]
    public void ReplacedGlobalIsNotConsulted()
        => Assert.Equal("true", Eval("""
            (() => {
                var expected = other.Map.prototype;
                other.Map = function () {};
                return protoOf(Map, nulled(other)) === expected;
            })()
            """));

    // ArraySpeciesCreate (10.4.2.2): another realm's %Array% makes this realm's array, and its
    // @@species is not read; a constructor of the other realm that is not %Array% is used.
    [Theory]
    [InlineData("map(x => x)")]
    [InlineData("filter(x => x)")]
    [InlineData("slice()")]
    [InlineData("splice(0)")]
    [InlineData("concat()")]
    public void AnotherRealmsArrayIsNoSpecies(string call)
    {
        Assert.Equal("true,0", Eval($$"""
            (() => {
                var reads = 0, array = [1];
                Object.defineProperty(other.Array, Symbol.species, { get() { reads++; } });
                array.constructor = other.Array;
                return [Object.getPrototypeOf(array.{{call}}) === Array.prototype, reads];
            })()
            """));
        Assert.Equal("true", Eval($$"""
            (() => {
                var array = [1], C = other.eval('(class extends Array {})');
                array.constructor = C;
                return Object.getPrototypeOf(array.{{call}}) === C.prototype;
            })()
            """));
    }

    // The realm whose error `new` of a constructor throws; `define(realm, source)` evaluates a class in a realm.
    private static string ErrorOf(string expression) => Eval("""
        (() => {
            var define = (realm, source) => realm.eval('(' + source + ')');
            try { EXPRESSION; } catch (e) {
                return e.name + (e instanceof other.Error ? ' other' : e instanceof Error ? ' main' : ' ?');
            }
            return 'no throw';
        })()
        """.Replace("EXPRESSION", expression));

    // [[Construct]] checks what a derived constructor's body leaves once it has completed, in the realm that constructs
    // (10.2.2), and `new` refuses what is no constructor there (13.3.5.1.1). An error of the body itself is of its own realm.
    [Theory]
    [InlineData("new (define(other, 'class extends Object { constructor() { return 1; } }'))", "TypeError main")]
    [InlineData("new (define(other, 'class extends Object { constructor() { try { return null; } catch { return {}; } } }'))", "TypeError main")]
    [InlineData("new (define(other, 'class extends Object { constructor() {} }'))", "ReferenceError main")]
    [InlineData("new (define(other, 'class extends Object { constructor() { this.x; } }'))", "ReferenceError other")]
    [InlineData("Reflect.construct(define(other, 'class extends Object { constructor() { return 1; } }'), [])", "TypeError main")]
    [InlineData("new (define(other, 'class extends Object { constructor() { return 1; } }').bind())", "TypeError main")]
    [InlineData("new (class extends define(other, 'class extends Object { constructor() { return 1; } }') {})", "TypeError main")]
    [InlineData("new (class extends define(other, 'class extends Object { constructor() { this.x; } }') {})", "ReferenceError other")]
    [InlineData("define(other, 'function (C) { new C; }')(class extends Object { constructor() { return 1; } })", "TypeError other")]
    [InlineData("new other.parseInt(0)", "TypeError main")]
    [InlineData("new (other.parseInt.bind())", "TypeError main")]
    [InlineData("new (define(other, '() => {}'))", "TypeError main")]
    [InlineData("new (define(globalThis, 'class extends Object { constructor() { return 1; } }'))", "TypeError main")]
    public void ErrorOfAConstructionIsOfTheConstructingRealm(string expression, string error)
        => Assert.Equal(error, ErrorOf(expression));
}
