using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The bindings of a C-style loop's head (ECMA-262 14.7.4.2). A `const` head has one environment, which every part of the loop
/// sees; a pass of the compiler, since deleted, renamed its names apart, so that a later declarator did not find an earlier one. The rename a `let`
/// head's update still gets took a property's name for a reference, left a pattern's targets out and lost a `?.`.
/// </summary>
public class ForHeadBindingTests
{
    [Theory]
    [InlineData("for (const a = 1, b = a; ; ) return b;", "1")]
    [InlineData("var a = 7; for (const a = 1, b = a; b < 2; ) return b;", "1")]
    [InlineData("for (const a = 1, f = () => a; ; f()) return f();", "1")]
    [InlineData("for (const f = () => f; f; ) return f() === f;", "true")]
    [InlineData("for (const [a, b = a] = [1], c = () => a + b; ; ) return c();", "2")]
    [InlineData("for (const { a, c: b = a + 1 } = { a: 1 }; a < 2; ) return a + b;", "3")]
    [InlineData("return eval('for (const a = 5, b = a; ; ) { b; break; }');", "5")]
    [InlineData("var g = (function* () { for (const a = yield, b = a; b; ) { yield b; return; } })(); g.next(); return g.next(5).value;", "5")]
    public void A_Const_Heads_Bindings_See_Each_Other(string body, string expected) => Assert.Equal(expected, Run(body));

    [Theory]
    [InlineData("var r = []; for (const o = { n: 0 }; o.n < 3; o.n++) { const o = r.length; r.push(o); } return r.join();", "0,1,2")]
    [InlineData("var c = 0; a: for (const o = { n: 0 }; o.n < 3; o.n++) { if (o.n == 1) continue a; c++; } return c;", "2")]
    [InlineData("var f = []; for (const o = { n: 0 }; o.n < 2; o.n++) f.push(() => o); return f[0]() === f[1]();", "true")]
    [InlineData("var n = 0; try { for (const i = 0; i < 2; i++) n++; } catch (e) { return e.name + n; }", "TypeError1")]
    [InlineData("var a = 'outer'; for (const a = 1; ; ) break; return a;", "outer")]
    [InlineData("var r; for (const j = 0; (function () { function g() { return x; } r = String(g()); var x = j; return false; })(); ) ; return r;", "undefined")]
    public void A_Const_Heads_Loop_Runs_In_One_Environment(string body, string expected) => Assert.Equal(expected, Run(body));

    [Theory]
    [InlineData("var o = { a: 0 }; for (let a = 5; o.a < 1 && a < 9; o.a++) a++; return o.a;", "1")]
    [InlineData("var n = 0, o = { i: 1 }; for (let i = 0; i < 2; i += o.i) n++; return n;", "2")]
    [InlineData("var n = 0, o = { i: 1 }; for (let i = 0; i < 2; i += o?.i) n++; return n;", "2")]
    [InlineData("var n = 0, a = [[1], null]; for (let i = 0; i < 2; i += a[i]?.[0] ?? 1) n++; return n;", "2")]
    [InlineData("var n = 0, a = null; for (let i = 0; i < 3; i += (a?.b(i).c, 1)) n++; return n;", "3")]
    [InlineData("var r = [], o; for (let i = 0; i < 2; o = { i }, r.push(o.i), i++) ; return r.join();", "0,1")]
    [InlineData("var n = 0; for (let i = 0; i < 2 && n < 9; ({ x: i } = { x: i + 1 })) n++; return n;", "2")]
    [InlineData("var n = 0; for (let i = 0; i < 2 && n < 9; ({ i } = { i: i + 1 })) n++; return n;", "2")]
    [InlineData("var n = 0; for (let i = 0; i < 2 && n < 9; ({ x: i = i + 1 } = {})) n++; return n;", "2")]
    [InlineData("var f = [], o; for (let i = 0; i < 2; ({ x: f[i] = () => i } = {}), i++) ; return f.length + ',' + f[0]();", "2,1")]
    public void A_Let_Heads_Update_Names_Its_Bindings_Alone(string body, string expected) => Assert.Equal(expected, Run(body));

    private static string Run(string body)
    {
        using var context = new JSContext();
        return context.Eval("String((function () { " + body + " })())").ToString();
    }
}
