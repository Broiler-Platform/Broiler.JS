using System.Runtime.CompilerServices;
using Broiler.JavaScript.BuiltIns.Array;
using Broiler.JavaScript.BuiltIns.Boolean;
using Broiler.JavaScript.BuiltIns.String;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Storage;

namespace Broiler.JavaScript.BuiltIns.Tests;

// An embedder can supply properties that are not in the object's property storage, by overriding
// [[OwnPropertyKeys]], [[GetOwnProperty]] and [[Get]]. Broiler.JSeal's exotic objects do, for
// localStorage and the collections of a document. Object.keys, Object.assign and for-in saw such
// properties; object spread, object rest and JSON.stringify read the storage and did not.
//
// This assembly has no access to the runtime's internals, as an embedder has none.
public class EmbedderSuppliedPropertiesTests
{
    /// <summary>An object with the ordinary property <c>own</c>, and <c>a</c> and <c>b</c> from the embedder.</summary>
    private sealed class Supplied : JSObject
    {
        private static readonly string[] Names = ["a", "b"];

        protected override bool UseObservableSpreadCopy => true;

        public override IElementEnumerator GetAllKeys(bool showEnumerableOnly = true, bool inherited = true)
        {
            var keys = new JSArray();
            var own = base.GetAllKeys(showEnumerableOnly, inherited);
            while (own.MoveNext(out var hasValue, out var key, out _))
                if (hasValue)
                    keys.Add(key);

            foreach (var name in Names)
                keys.Add(new JSString(name));

            return keys.GetElementEnumerator();
        }

        public override JSValue GetOwnPropertyDescriptor(JSValue name)
        {
            if (name.IsSymbol || !Names.Contains(name.ToString()))
                return base.GetOwnPropertyDescriptor(name);

            var descriptor = new JSObject();
            descriptor["value"] = new JSString(name + "!");
            descriptor["writable"] = descriptor["enumerable"] = descriptor["configurable"] = JSBoolean.True;
            return descriptor;
        }

        protected override JSValue GetValue(KeyString key, JSValue receiver, bool throwError = true) =>
            Names.Contains(key.ToString()) ? new JSString(key + "!") : base.GetValue(key, receiver, throwError);
    }

    private static string Eval(string expression)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Clr.DefaultClrInterop).TypeHandle);
        using var context = new JSContext();
        var supplied = new Supplied();
        supplied["own"] = JSBoolean.True;
        context["o"] = supplied;
        return context.Eval(expression).ToString();
    }

    // The first four were right.
    [Theory]
    [InlineData("Object.keys(o).join()", "own,a,b")]
    [InlineData("(function () { var r = []; for (var k in o) r.push(k); return r.join(); })()", "own,a,b")]
    [InlineData("JSON.stringify(Object.assign({}, o))", """{"own":true,"a":"a!","b":"b!"}""")]
    [InlineData("JSON.stringify(o, ['b', 'own'])", """{"b":"b!","own":true}""")]
    [InlineData("JSON.stringify(o)", """{"own":true,"a":"a!","b":"b!"}""")]
    [InlineData("JSON.stringify([{ x: o }])", """[{"x":{"own":true,"a":"a!","b":"b!"}}]""")]
    [InlineData("JSON.stringify(o, (k, v) => k === 'a' ? undefined : v)", """{"own":true,"b":"b!"}""")]
    [InlineData("JSON.stringify({ ...o })", """{"own":true,"a":"a!","b":"b!"}""")]
    [InlineData("JSON.stringify({ a: 0, ...o, b: 0 })", """{"a":"a!","own":true,"b":0}""")]
    [InlineData("JSON.stringify((({ a, ...rest }) => rest)(o))", """{"own":true,"b":"b!"}""")]
    [InlineData("JSON.stringify({ ...new Proxy(o, {}) })", """{"own":true,"a":"a!","b":"b!"}""")]
    [InlineData("Object.keys(new Proxy(o, { ownKeys: t => Reflect.ownKeys(t) })).join()", "own,a,b")]
    public void EveryWayToCopyTheObjectSeesThem(string expression, string expected) => Assert.Equal(expected, Eval(expression));

    // What an ordinary object's copy has or leaves out, this one's does, too.
    [Theory]
    [InlineData("var s = Symbol(); o[s] = 1; ({ ...o })[s] + ',' + (({ a, ...rest }) => rest)(o)[s]", "1,1")]
    [InlineData("var s = Symbol(); Object.defineProperty(o, s, { value: 1 }); s in { ...o }", "false")]
    [InlineData("Object.defineProperty(o, 'hidden', { value: 1 }); ('hidden' in { ...o }) + JSON.stringify(o)", """false{"own":true,"a":"a!","b":"b!"}""")]
    [InlineData("var n = 0; Object.defineProperty(o, 'g', { get: () => ++n, enumerable: true }); ({ ...o }).g + ',' + n", "1,1")]
    public void SymbolsHiddenPropertiesAndGetters(string source, string expected) => Assert.Equal(expected, Eval(source));

    // 7.3.25 CopyDataProperties copies symbol keys. A String object is copied through the same
    // path, for its characters, and lost its own ones.
    [Theory]
    [InlineData("({ ...w })[s] + ({ ...w })[0]")]
    [InlineData("(({ 1: x, ...rest }) => rest[s] + rest[0])(w)")]
    [InlineData("((c) => c[s] + c[0])(Object.assign({}, w))")]
    public void ACopyOfAStringObjectHasItsSymbols(string copy) => Assert.Equal("1a", Eval($"var s = Symbol(), w = new String('ab'); w[s] = 1; {copy}"));
}
