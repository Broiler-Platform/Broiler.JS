using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// `super` in an object literal's method, getter or setter reads from the prototype of the object, its [[HomeObject]]
/// (ECMA-262 13.2.5.5 and 13.3.7.3), wherever in the method it stands. The compiler makes the home object only for a literal
/// whose methods use `super`, and its scan did not look into a declaration, a `switch` case, a `catch` parameter or an entry
/// of an object pattern: there `super.p` read the object itself, `super.m()` threw InvalidProgramException, and a getter that
/// read its own name through `super` called itself without end.
/// </summary>
public class ObjectLiteralMethodSuperTests
{
    [Theory]
    [InlineData("var x = super.p; return x;")]
    [InlineData("let x = super.m(); return x;")]
    [InlineData("const f = () => { var x = super.p; return x; }; return f();")]
    [InlineData("for (var i = super.p; ;) return i;")]
    [InlineData("for (let i = super.p; ;) return i;")]
    [InlineData("for (const i of [super.p]) return i;")]
    [InlineData("switch (1) { case 1: return super.p; }")]
    [InlineData("switch (2) { case super.p: return 2; default: return 0; }")]
    [InlineData("var { x = super.p } = {}; return x;")]
    [InlineData("var { [super.p]: x } = { 2: 2, 1: 1 }; return x;")]
    [InlineData("var x; ({ a: x = super.p } = {}); return x;")]
    [InlineData("try { throw {}; } catch ({ x = super.p }) { return x; }")]
    [InlineData("var o = { [super.p]: 2 }; return o[2];")]
    [InlineData("var x = eval('super.p'); return x;")]
    [InlineData("class A { static [super.p]() { return 2; } } return A[2]();")]
    public void A_Method_Reads_The_Prototypes_Property(string body)
        => Assert.Equal("2", Eval("({ __proto__: { p: 2, m() { return 2; } }, p: 1, m() { return 1; }, t() { " + body + " } }).t()"));

    [Fact]
    public void A_Getter_Reads_Its_Own_Name_From_The_Prototype()
        => Assert.Equal("2", Eval("({ __proto__: { get p() { return 2; } }, get p() { let v = super.p; return v; } }).p"));

    [Fact]
    public void A_Setter_Reads_From_The_Prototype()
        => Assert.Equal("5", Eval("var r; ({ __proto__: { p: 2 }, set q(v) { var x = super.p; r = v + x; } }).q = 3; r"));

    [Theory]
    [InlineData("async t() { var x = super.p; return x; }", "o.t().then(v => r = v)")]
    [InlineData("*t() { var x = super.p; yield x; }", "r = o.t().next().value")]
    public void An_Async_Or_Generator_Method_Reads_The_Prototypes_Property(string method, string run)
    {
        using var context = new JSContext();
        context.Execute("var r, o = { __proto__: { p: 2 }, p: 1, " + method + " }; " + run);
        Assert.Equal("2", context.Eval("r").ToString());
    }

    [Fact]
    public void A_Nested_Literals_Method_Has_Its_Own_Home_Object()
        => Assert.Equal("2,3", Eval(
            "({ __proto__: { p: 2 }, t() { var a = super.p, o = { __proto__: { p: 3 }, u() { var b = super.p; return b; } }; return [a, o.u()].join(); } }).t()"));

    private static string Eval(string code)
    {
        using var context = new JSContext();
        return context.Eval(code).ToString();
    }
}
