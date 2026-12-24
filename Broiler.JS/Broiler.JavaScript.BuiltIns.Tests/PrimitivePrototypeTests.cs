using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.BuiltIns.Tests;

/// <summary>
/// What a number, a boolean, a symbol or a BigInt gets from its prototype, which it looks up in the current realm for every
/// access and does not keep.
/// </summary>
public class PrimitivePrototypeTests
{
    /// <summary>An index is looked up on the prototype of a primitive like any other name (§6.2.5.5 GetValue).</summary>
    [Theory]
    [InlineData("Number.prototype[0] = 'zero'; (5)[0] + (7)[0];", "zerozero")]
    [InlineData("Boolean.prototype[1] = 'one'; true[1] + false[1];", "oneone")]
    [InlineData("Symbol.prototype[2] = 'two'; Symbol()[2] + Symbol.iterator[2];", "twotwo")]
    [InlineData("Object.defineProperty(Number.prototype, 3, { get() { 'use strict'; return typeof this + this; } }); (5)[3];", "number5")]
    [InlineData("typeof (5)[4];", "undefined")]
    public void AnIndexIsLookedUpOnThePrototypeOfAPrimitive(string script, string expected)
    {
        using var realm = new JSContext();
        Assert.Equal(expected, realm.Eval(script).ToString());
    }

    /// <summary>An accessor there runs with the primitive itself for <c>this</c>, by a name, a symbol or an index.</summary>
    [Theory]
    [InlineData("'k'")]
    [InlineData("Symbol('k')")]
    [InlineData("4")]
    public void AnAccessorOfThePrototypeGetsThePrimitive(string key)
    {
        using var realm = new JSContext();
        Assert.Equal("number5|number5=1,boolean true|booleantrue=1", realm.Eval($$"""
            var key = {{key}}, seen;
            function ask(value, prototype) {
                Object.defineProperty(prototype, key, {
                    get() { 'use strict'; return typeof this + (typeof this === 'number' ? '' : ' ') + this; },
                    set(v) { 'use strict'; seen = typeof this + this + '=' + v; }
                });
                value[key] = 1;
                return value[key] + '|' + seen;
            }
            [ask(5, Number.prototype), ask(true, Boolean.prototype)].join();
            """).ToString());
    }

    [Fact]
    public void ThePrototypeGivesNoPrivateFields()
    {
        using var realm = new JSContext();
        Assert.Equal("TypeError,TypeError", realm.Eval("""
            class P { #x = 1; static read(o) { return o.#x; } static write(o) { o.#x = 2; } }
            [P.read, P.write].map(function (f) { try { f(5); return 'none'; } catch (e) { return e.name; } }).join();
            """).ToString());
    }

    /// <summary>Realms that take turns with the same symbol, boolean and number each see their own prototype.</summary>
    [Fact]
    public void ASharedValueHasThePrototypeOfTheRealmThatUsesIt()
    {
        using var first = new JSContext();
        using var second = new JSContext();
        const string who = "[Symbol.iterator, true, 5].map(function (v) { return v.who + v.ask() + Object(v).who + (Object.getPrototypeOf(v) === Object(v).constructor.prototype); }).join();";
        foreach (var (realm, name) in new[] { (first, "first"), (second, "second") })
        {
            realm.Eval($"[Symbol, Boolean, Number].forEach(function (c) {{ c.prototype.who = '{name}'; c.prototype.ask = function () {{ return '{name}'; }}; }});");
        }

        for (var i = 0; i < 3; i++)
        {
            Assert.Equal("firstfirstfirsttrue,firstfirstfirsttrue,firstfirstfirsttrue", first.Eval(who).ToString());
            Assert.Equal("secondsecondsecondtrue,secondsecondsecondtrue,secondsecondsecondtrue", second.Eval(who).ToString());
        }
    }
}
