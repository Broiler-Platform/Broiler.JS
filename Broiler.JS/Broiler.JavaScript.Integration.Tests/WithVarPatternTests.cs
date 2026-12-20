using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A <c>var</c> with a pattern, or in the head of a <c>for</c>, inside a <c>with</c> whose object has the name (ECMA-262 8.6.2,
/// 8.6.3, 14.3.2.1 and 14.7.5.6). In a context with the default options and in a script host's.
/// </summary>
public class WithVarPatternTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            context.Eval("var result; function out(value) { result = value; }");
            var value = context.Eval(source);
            var result = context.Eval("result");
            Assert.Equal(expected, (result.IsUndefined ? value : result).ToString());
        }
    }

    [Theory]
    [InlineData("var [a] = [3];", "3")]
    [InlineData("var [a = 3] = [];", "3")]
    [InlineData("var [, a] = [2, 3];", "3")]
    [InlineData("var [...a] = [3, 4];", "3,4")]
    [InlineData("var [[a]] = [[3]];", "3")]
    [InlineData("var { a } = { a: 3 };", "3")]
    [InlineData("var { a = 3 } = {};", "3")]
    [InlineData("var { b: a } = { b: 3 };", "3")]
    [InlineData("var { b: a = 3 } = {};", "3")]
    [InlineData("var { ['b']: a = 3 } = {};", "3")]
    [InlineData("var { b: { c: [a] } } = { b: { c: [3] } };", "3")]
    [InlineData("var { b, ...a } = { b: 1, toString() { return 3; } };", "3")]
    [InlineData("for (var a of [2, 3]);", "3")]
    [InlineData("for (var a in { k: 1 });", "k")]
    [InlineData("for (var a = 3 in {});", "3")]
    [InlineData("for (var [a] of [[3]]);", "3")]
    [InlineData("for (var { b: a } of [{ b: 3 }]);", "3")]
    [InlineData("for (var [a] in { k: 1 });", "k")]
    [InlineData("for (var [a] = [3]; ;) break;", "3")]
    [InlineData("try { throw 1; } catch (e) { var [a] = [e + 2]; }", "3")]
    public void A_Var_Stores_Into_The_Object_That_Has_Its_Name(string declaration, string value)
    {
        const string Result = "return [String(o.a), String(p.a), String(a)].join('|');";
        const string Blocked = "[Symbol.unscopables]: { a: true }";

        Check(value + "|2|undefined", $"(function () {{ var o = {{ a: 1 }}, p = {{ a: 2 }}; with (p) with (o) {{ {declaration} }} {Result} }})()");
        Check(value + "|undefined|undefined", $"(function () {{ var o = {{ a: 1 }}, p = {{}}; with (o) with (p) {{ {declaration} }} {Result} }})()");
        Check(value + "|2|undefined", $"(function () {{ var o = {{ a: 1 }}, p = {{ a: 2, {Blocked} }}; with (o) with (p) {{ {declaration} }} {Result} }})()");
        // With a direct eval in the function, and in a generator.
        Check(value + "|2|undefined", $"(function () {{ eval(''); var o = {{ a: 1 }}, p = {{ a: 2 }}; with (p) with (o) {{ {declaration} }} {Result} }})()");
        Check(value + "|2|undefined", $"(function () {{ var g = (function* () {{ var o = {{ a: 1 }}, p = {{ a: 2 }}; with (p) with (o) {{ yield; {declaration} yield; }} {Result} }})(); g.next(); g.next(); return g.next().value; }})()");
        // Each object blocks the name, or the name is a variable of a function inside them.
        Check("1|2|" + value, $"(function () {{ var o = {{ a: 1, {Blocked} }}, p = {{ a: 2, {Blocked} }}; with (o) with (p) {{ {declaration} }} {Result} }})()");
        Check("1|2|" + value, $"(function () {{ var o = {{ a: 1 }}, p = {{ a: 2 }}; with (o) with (p) {{ return (function () {{ with ({{}}) {{ {declaration} }} {Result} }})(); }} }})()");
        // A script's own, and eval code's.
        Check(value + "|2|undefined", $"var o = {{ a: 1 }}, p = {{ a: 2 }}; with (p) with (o) {{ {declaration} }} (function () {{ {Result} }})()");
        var code = declaration.Replace("'", "\\'");
        Check(value + "|2|undefined", $"(function () {{ var o = {{ a: 1 }}, p = {{ a: 2 }}; with (p) with (o) {{ eval('{code}'); }} {Result} }})()");
        Check(value + "|2|undefined", $"(function () {{ var o = {{ a: 1 }}, p = {{ a: 2 }}; with (p) with (o) {{ eval('with ({{}}) {{ {code} }}'); }} {Result} }})()");
        Check("1|2|" + value, $"(function () {{ var o = {{ a: 1 }}, p = {{ a: 2 }}; with (o) with (p) {{ return (function () {{ var a; eval('with ({{}}) {{ {code} }}'); {Result} }})(); }} }})()");
        Check("1|2|" + value, $"(function () {{ var o = {{ a: 1 }}, p = {{ a: 2 }}; with (o) with (p) {{ return (function () {{ eval('with ({{}}) {{ {code} }}'); {Result} }})(); }} }})()");
    }

    [Theory]
    // Two names, each its own object.
    [InlineData("(function () { var o = { a: 1 }, p = { b: 2 }; with (o) with (p) { var [a, b, c] = [3, 4, 5]; } return [o.a, p.b, typeof a, typeof b, c].join(); })()", "3,4,undefined,undefined,5")]
    // A parameter and a constant of the same name.
    [InlineData("(function (a) { var o = { a: 1 }; with (o) { var [a] = [3]; } return [o.a, a].join(); })(9)", "3,9")]
    [InlineData("(function () { var o = { a: 1 }; with (o) { let [a] = [3]; for (const a of [4]); for (let a in { k: 1 }); } return o.a; })()", "1")]
    // A closure made in the loop reads the object.
    [InlineData("(function () { var o = { a: 1 }, f; with (o) { for (var a of [2, 3]) f = () => a; } return [o.a, a, f()].join(); })()", "3,,3")]
    // A frozen object keeps its value, and the variable gets none.
    [InlineData("(function () { var o = Object.freeze({ a: 1 }); with (o) { var [a] = [3]; } return [o.a, a].join(); })()", "1,")]
    // A function takes the name of the variable.
    [InlineData("(function () { var o = { f: 1, g: 1, h: 1 }; with (o) { var [f = function () {}] = [], { b: g = () => 1 } = {}; for (var h = class {} in {}); } return [o.f.name, o.g.name, o.h.name].join(); })()", "f,g,h")]
    [InlineData("(function () { var o = { a: 1 }; (async function () { with (o) { for await (var a of [1, 2]); var [b] = [a]; } out([o.a, a, b].join()); })(); })()", "2,,2")]
    public void A_Var_Pattern_In_A_With_Keeps_Names_Apart(string source, string expected)
        => Check(expected, source);

    [Theory]
    // The name is resolved once, before the value is read, and the default does not change where the value goes.
    [InlineData("var { b: a = log.push('default') } = source;", "has,get b,default,has,set")]
    [InlineData("var { ...a } = source;", "has,get b,has,set")]
    [InlineData("var [a = log.push('default')] = { [Symbol.iterator]() { return { next() { log.push('next'); return { done: true }; } }; } };", "has,next,default,has,set")]
    [InlineData("for (var a of { [Symbol.iterator]() { return { next() { log.push('next'); return { done: log.length > 4 }; } }; } });", "next,has,has,set,next")]
    [InlineData("for (var a = log.push('init') in {});", "has,init,has,set")]
    public void A_Var_Resolves_Its_Name_Before_Its_Value(string declaration, string expected)
        => Check(expected, "(function () { var log = [], source = { get b() { log.push('get b'); } }; var o = new Proxy({ a: 1 }, {"
            + " has(t, k) { if (k === 'a') log.push('has'); return k in t; }, set(t, k, v) { log.push('set'); t[k] = v; return true; }, get(t, k) { return t[k]; } });"
            + $" with (o) {{ {declaration} }} return log.join(); }})()");

    [Theory]
    [InlineData("var [a = delete o.a] = [];")]
    [InlineData("var { b: a = delete o.a } = {};")]
    [InlineData("for (var a = delete o.a in {});")]
    public void A_Default_That_Deletes_The_Property_Leaves_The_Reference(string declaration)
        => Check("true,undefined", $"(function () {{ var o = {{ a: 1 }}; with (o) {{ {declaration} }} return [o.a, typeof a].join(); }})()");
}
