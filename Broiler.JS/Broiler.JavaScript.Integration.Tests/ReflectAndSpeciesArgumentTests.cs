using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

// Steps the staging tests of test262 read: staging/sm/Reflect/construct.js and set.js, staging/sm/Array/species.js,
// staging/sm/ArrayBuffer/slice-species.js, staging/sm/TypedArray/constructor-buffer-sequence.js and
// staging/sm/JSON/parse-with-source.js.
public class ReflectAndSpeciesArgumentTests
{
    private static string Eval(string expression)
    {
        using var context = new JSContext();
        return context.Eval("String((() => { " + expression + " })())").ToString();
    }

    // An explicit undefined is the argument, and only an absent one takes the default.
    [Theory]
    [InlineData("return Reflect.set({}, 'x', 0, undefined);", "false")]
    [InlineData("return Reflect.set({}, 'x', 0);", "true")]
    [InlineData("var t = 1; Reflect.set({ set x(v) { 'use strict'; t = this; } }, 'x', 0, undefined); return t;", "undefined")]
    [InlineData("return Reflect.get({ get x() { 'use strict'; return this; } }, 'x', undefined);", "undefined")]
    [InlineData("var o = { get x() { return this; } }; return Reflect.get(o, 'x') === o;", "true")]
    [InlineData("try { Reflect.construct(Object, [], undefined); } catch (e) { return e.name; }", "TypeError")]
    [InlineData("return Reflect.construct(Array, [3]).length;", "3")]
    public void GivenUndefinedIsNoDefault(string body, string expected) => Assert.Equal(expected, Eval(body));

    // OrdinarySetWithOwnDescriptor (10.1.9.2) defines the value alone on a receiver that has the property.
    [Fact]
    public void ReceiverWithThePropertyIsGivenItsValueOnly()
    {
        Assert.Equal("{\"value\":5}", Eval("""
            var seen;
            Reflect.set({}, 'p', 5, new Proxy({ p: 1 }, { defineProperty(t, k, d) { seen = JSON.stringify(d); return true; } }));
            return seen;
            """));
        Assert.Equal("{\"value\":5,\"writable\":true,\"enumerable\":false,\"configurable\":false}", Eval("""
            var receiver = Object.defineProperty({}, 'p', { value: 1, writable: true });
            Reflect.set({}, 'p', 5, receiver);
            return JSON.stringify(Object.getOwnPropertyDescriptor(receiver, 'p'));
            """));
    }

    [Theory]
    [InlineData("var a = [1, , 3, , ]; a.constructor = { [Symbol.species]: Object }; return a.slice().length;", "4")]
    [InlineData("var a = [1, 2]; a.length = 5; return a.slice(1).length;", "4")]
    [InlineData("return [1, 2, 3].slice(3).length;", "0")]
    public void SliceSetsTheLength(string body, string expected) => Assert.Equal(expected, Eval(body));

    [Theory]
    [InlineData("new Proxy(function (n) { return new ArrayBuffer(n); }, {})", "4")]
    [InlineData("() => {}", "TypeError")]
    [InlineData("new Proxy(() => {}, {})", "TypeError")]
    [InlineData("{}", "TypeError")]
    public void ArrayBufferSpeciesIsAnyConstructor(string species, string expected)
        => Assert.Equal(expected, Eval($$"""
            var b = new ArrayBuffer(8);
            b.constructor = { [Symbol.species]: {{species}} };
            try { return b.slice(4).byteLength; } catch (e) { return e.name; }
            """));

    // The buffer an argument's conversion detaches is refused before its length is looked at (23.2.5.1.3).
    [Theory]
    [InlineData("new Int32Array(b, detach(0), 0)")]
    [InlineData("new Int32Array(b, 0, detach(0))")]
    [InlineData("new Int32Array(b, detach(64))")]
    [InlineData("new Int32Array(b, 0, detach(64))")]
    public void TypedArrayOfADetachedBufferIsATypeError(string expression)
        => Assert.Equal("TypeError", Eval($$"""
            var b = new ArrayBuffer(8), detach = value => ({ valueOf() { b.transfer(); return value; } });
            try { {{expression}}; } catch (e) { return e.name; }
            """));

    [Theory]
    [InlineData("""return source(' "s" ');""", "\"s\"")]
    [InlineData("""return source('\t1.50\n');""", "1.50")]
    [InlineData("""return source('{"a":"b","c":"xy"}', function (k) { if (k === 'a') this.c = 'x' + 'y'; });""", "\"b\",\"xy\",")]
    [InlineData("""return source('{"a":1,"c":0}', function (k) { if (k === 'a') this.c = -0; });""", "1,,")]
    [InlineData("""return source('{"a":1,"c":2}', function (k) { if (k === 'a') this.c = 3; });""", "1,,")]
    public void ReviverIsGivenTheSourceOfAnUnchangedValue(string body, string expected)
    {
        using var context = new JSContext(experimentalFeatures: JavaScriptFeatureFlags.JsonParseSourceTextAccess);
        Assert.Equal(expected, context.Eval("String((() => { " + """
            function source(text, change) {
                var sources = [];
                JSON.parse(text, function (key, value, context) {
                    sources.push(context.source);
                    change?.call(this, key);
                    return value;
                });
                return sources;
            }
            """ + body + " })())").ToString());
    }
}
