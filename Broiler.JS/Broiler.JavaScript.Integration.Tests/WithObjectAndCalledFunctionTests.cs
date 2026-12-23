using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The names of a function called from inside a <c>with</c> statement it is not written in (ECMA-262 9.1 and 10.2): the object of
/// that <c>with</c> is no part of its scopes. In a context with the default options its caller's objects were searched too. The
/// expected values are node's.
/// </summary>
public class WithObjectAndCalledFunctionTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            Assert.Equal(expected, context.Eval("var x = 'g', o = { x: 'o' }, p = { x: 'p' }; " + source).ToString());
        }
    }

    [Theory]
    [InlineData("x", "g,g,o")]
    [InlineData("typeof x", "string,g,o")]
    [InlineData("(x = 1)", "1,1,o")]
    [InlineData("(x += 1)", "g1,g1,o")]
    [InlineData("(x &&= 1)", "1,1,o")]
    [InlineData("x++", "NaN,NaN,o")]
    [InlineData("delete x", "false,g,o")]
    [InlineData("(() => x)()", "g,g,o")]
    [InlineData("eval('x')", "g,g,o")]
    [InlineData("eval('(() => x)()')", "g,g,o")]
    [InlineData("(0, eval)('x')", "g,g,o")]
    [InlineData("Function('return x')()", "g,g,o")]
    public void A_Called_Function_Does_Not_See_The_Object(string body, string expected)
    {
        const string Result = "; [r, x, o.x].join()";
        Check(expected, "function f() { return " + body + " } var r; with (o) { r = f(); }" + Result);
        Check(expected, "var f = { get v() { return " + body + " } }, r; with (o) { r = f.v; }" + Result);
        Check(expected, "class C { m() { return " + body.Replace("delete x", "false") + " } } var r; with (o) { r = new C().m(); }" + Result);
        Check(expected, "function* f() { yield " + body + " } var r; with (o) { r = f().next().value; }" + Result);
        Check(expected, "function f() { return " + body + " } var r; with (o) { r = eval('f()'); }" + Result);
        Check(expected, "function f() { return " + body + " } var r; with (o) { [1].forEach(() => { r = f(); }); }" + Result);
        Check(expected, "function f() { with ({ q: 1 }) { return " + body + " } } var r; with (o) { r = f(); }" + Result);
        Check(expected, "var f; with ({ q: 1 }) { f = () => " + body + "; } var r; with (o) { r = f(); }" + Result);
    }

    [Theory]
    // What the function is written inside, it sees wherever it is called.
    [InlineData("var f; with (p) { f = () => x; } with (o) { f(); }", "p")]
    [InlineData("var f; with (p) { f = () => eval('x'); } with (o) { eval('f()'); }", "p")]
    [InlineData("function f() { with (p) { return x; } } with (o) { f(); }", "p")]
    [InlineData("with (p) { with (o) { (() => x)(); } }", "o")]
    [InlineData("with (o) { eval('(() => x)()'); }", "o")]
    // Its maker's caller is no part of what it closes over.
    [InlineData("function make() { with ({ q: 1 }) { return () => x; } } var f; with (o) { f = make(); } f();", "g")]
    [InlineData("function make() { eval('var w'); with ({ q: 1 }) { return () => x; } } var f; with (o) { f = make(); } f();", "g")]
    [InlineData("function make() { with ({ q: 1 }) { return () => x; } } var f; with (o) { f = make(); f(); }", "g")]
    // A generator resumed inside another `with`.
    [InlineData("function* f() { with ({ q: 1 }) { yield 1; yield x; } } var i = f(); i.next(); with (o) { i.next().value; }", "g")]
    [InlineData("var i; with (p) { i = (function* () { yield 1; yield x; })(); } i.next(); with (o) { i.next().value; }", "p")]
    public void A_Function_Sees_The_Objects_It_Is_Written_Inside(string source, string expected) => Check(expected, source);
}
