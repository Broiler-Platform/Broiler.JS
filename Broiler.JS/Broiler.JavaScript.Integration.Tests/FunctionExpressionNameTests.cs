using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The name of a named function expression is bound in a scope of its own around the function (ECMA-262 15.2.5), so a
/// parameter of that name, and a <c>var</c> or function a sloppy direct eval declares, are other bindings than it. They were
/// one with the name, which is read-only.
/// </summary>
public class FunctionExpressionNameTests
{
    private static string Run(string source)
    {
        using var context = new JSContext();
        return context.Eval(source).ToString();
    }

    [Theory]
    [InlineData("(function f() { eval('function f(){return 1}'); return f(); })()", "1")]
    [InlineData("(function f() { eval('var f=3'); return typeof f; })()", "number")]
    [InlineData("(function f() { eval('var f'); return typeof f; })()", "undefined")]
    [InlineData("(function f() { eval('{ function f(){return 1} }'); return f(); })()", "1")]
    [InlineData("(function f() { eval('if (0) function f(){}'); return typeof f; })()", "undefined")]
    [InlineData("(function f() { return eval('var f=3; f'); })()", "3")]
    [InlineData("(function f() { return eval('var r=typeof f; var f=3; r'); })()", "undefined")]
    [InlineData("(function f() { eval('var f=3'); f = 4; f += 1; f++; return f; })()", "6")]
    [InlineData("(function f() { eval('var f=3'); eval('f=5'); return f; })()", "5")]
    [InlineData("(function f() { eval('var f=3'); [f] = [9]; return f; })()", "9")]
    [InlineData("(function f() { var g = () => typeof f; var a = g(); eval('var f=3'); return a + g(); })()", "functionnumber")]
    [InlineData("(function f() { eval('var f=3'); return () => f; })()()", "3")]
    [InlineData("(function f(p = eval('var f=3'), q = () => f) { return q(); })()", "3")]
    [InlineData("(function f() { eval(\"1; eval('var f=3')\"); return f; })()", "3")]
    [InlineData("(function f() { eval('var f=3'); with ({}) { return f; } })()", "3")]
    [InlineData("(function* f() { eval('var f=3'); yield f; })().next().value", "3")]
    [InlineData("eval('(function f() { eval(\"var f=3\"); return f; })()')", "3")]
    // An eval of a function inside: that function's.
    [InlineData("(function f() { return (function () { eval('var f=3'); return f; })() + typeof f; })()", "3function")]
    [InlineData("(function f() { return (() => { eval('var f=3'); return f; })() + typeof f; })()", "3function")]
    [InlineData("(function f() { eval(''); return (function f() { eval('var f=1'); return f; })() + typeof f; })()", "1function")]
    public void An_Eval_Declares_Beside_The_Name(string source, string expected)
        => Assert.Equal(expected, Run(source));

    [Theory]
    // The function's own binding, with no eval.
    [InlineData("(function f(f) { return f; })(1)", "1")]
    [InlineData("(function f(f) { f = 2; return (() => f)(); })(1)", "2")]
    [InlineData("(function f(f) { return arguments[0] + f; })(1)", "2")]
    [InlineData("(function f(f = 1) { return f; })()", "1")]
    [InlineData("(function f({ f }) { return f; })({ f: 2 })", "2")]
    [InlineData("(function f(...f) { return f.length; })(1, 2)", "2")]
    [InlineData("(function* f(f) { yield f; })(1).next().value", "1")]
    [InlineData("(function f(f) { eval('var f=3'); return f; })(1)", "3")]
    [InlineData("(function f() { var f; return typeof f; })()", "undefined")]
    [InlineData("(function arguments() { return typeof arguments + arguments.length; })(1)", "object1")]
    [InlineData("(function arguments() { return (() => typeof arguments)(); })()", "object")]
    public void A_Parameter_Or_Var_Is_The_Functions_Own(string source, string expected)
        => Assert.Equal(expected, Run(source));

    [Theory]
    // The name itself stays read-only, and the function's.
    [InlineData("(function f() { eval(''); f = 3; f++; [f] = [4]; return typeof f; })()", "function")]
    [InlineData("(function f() { eval('f=3'); return typeof f; })()", "function")]
    [InlineData("(function f() { return (function () { eval('f=3'); return typeof f; })(); })()", "function")]
    [InlineData("(function f() { 'use strict'; eval(''); try { f = 1; } catch (e) { return e.name; } })()", "TypeError")]
    [InlineData("(function f() { 'use strict'; try { eval('f=1'); } catch (e) { return e.name; } })()", "TypeError")]
    [InlineData("(function f() { eval(''); try { (() => { 'use strict'; f = 1; })(); } catch (e) { return e.name; } })()", "TypeError")]
    [InlineData("(function f(n) { eval(''); return n ? n + f(n - 1) : 0; })(3)", "6")]
    // And apart from a binding of the name outside.
    [InlineData("var f = 10; (function f() { eval('f=3'); f = 4; return typeof f; })() + f", "function10")]
    [InlineData("var f = 10; (function f() { eval('var f=3'); return f; })() + f", "13")]
    [InlineData("var f = 10; (function f() { with ({}) { f = 3; return typeof f; } })() + f", "function10")]
    [InlineData("(function () { var f = 1; return (function f() { eval('f=5'); f = 6; return typeof f; })() + f; })()", "function1")]
    [InlineData("(function f() { eval('var f=3'); return 'f' in globalThis; })()", "false")]
    public void The_Name_Keeps_The_Function(string source, string expected)
        => Assert.Equal(expected, Run(source));
}
