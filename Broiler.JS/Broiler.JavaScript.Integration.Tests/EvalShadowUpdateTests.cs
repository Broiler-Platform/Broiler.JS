using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// <c>++</c> and <c>--</c> on a name a sloppy direct eval may introduce over a binding outside its function (ECMA-262 13.4.2 to
/// 13.4.5). The step stepped the outer binding, or threw where an assignment to the name stood before it.
/// </summary>
public class EvalShadowUpdateTests
{
    private static string Run(string source)
    {
        using var context = new JSContext();
        return context.Eval(source).ToString();
    }

    [Theory]
    [InlineData("x++", "5,6,1")]
    [InlineData("++x", "6,6,1")]
    [InlineData("x--", "5,4,1")]
    [InlineData("--x", "4,4,1")]
    [InlineData("(x)++", "5,6,1")]
    public void An_Update_Steps_The_Binding_The_Eval_Introduced(string update, string expected)
    {
        Assert.Equal(expected, Run($"(function () {{ var x = 1; return (function () {{ eval('var x=5'); var r = {update}; return [r, x]; }})() + ',' + x; }})()"));
        // A shadow an earlier reference made is stepped, not assigned to.
        Assert.Equal(expected, Run($"(function () {{ var x = 1; return (function () {{ eval('var x=4'); x += 1; var r = {update}; return [r, x]; }})() + ',' + x; }})()"));
        // In a closure, in a parameter list, and over an outer constant.
        Assert.Equal(expected, Run($"(function () {{ var x = 1; return (function () {{ eval('var x=5'); return (() => {{ 'use strict'; var r = {update}; return [r, x]; }})(); }})() + ',' + x; }})()"));
        Assert.Equal(expected, Run($"(function () {{ var x = 1; return (function (p = eval('var x=5'), r = {update}) {{ return [r, x]; }})() + ',' + x; }})()"));
        Assert.Equal(expected, Run($"(function () {{ const x = 1; return (function () {{ eval('var x=5'); var r = {update}; return [r, x]; }})() + ',' + x; }})()"));
    }

    [Theory]
    [InlineData("x++", "1,2,2")]
    [InlineData("++x", "2,2,2")]
    [InlineData("x--", "1,0,0")]
    [InlineData("--x", "0,0,0")]
    public void An_Update_Steps_The_Outer_Binding_While_The_Eval_Has_Not_Introduced_The_Name(string update, string expected)
    {
        // The eval does not run, introduces another name, or runs after the step.
        Assert.Equal(expected, Run($"(function () {{ var x = 1; return (function (run) {{ if (run) eval('var x=5'); var r = {update}; return [r, x]; }})(false) + ',' + x; }})()"));
        Assert.Equal(expected, Run($"(function () {{ var x = 1; return (function () {{ eval('var y=5'); var r = {update}; return [r, x]; }})() + ',' + x; }})()"));
        Assert.Equal(expected, Run($"(function () {{ var x = 1; return (function () {{ var r = [{update}, x]; eval('var x=5'); return r; }})() + ',' + x; }})()"));
        Assert.Equal(expected, Run($"var x = 1; (function () {{ eval(''); var r = {update}; return [r, x]; }})() + ',' + globalThis.x"));
    }

    [Theory]
    // The issue's two cases, and a `for` update clause.
    [InlineData("(function () { var x = 1; return (function () { eval('var x=5'); x++; return x; })(); })()", "6")]
    [InlineData("(function () { var x = 1; return (function () { eval('var x=5'); x += 1; x++; return x; })(); })()", "7")]
    [InlineData("(function () { var x = 1; return (function () { eval('var x=5'); for (var c = 0; c < 3; x++) c++; return x; })() + ',' + x; })()", "8,1")]
    // Each step takes the innermost eval that introduced the name.
    [InlineData("(function () { var x = 1; return (function () { eval('var x=5'); return (function () { eval('var x=9'); x++; return x; })() + ',' + x; })() + ',' + x; })()", "10,5,1")]
    [InlineData("(function () { var x = 1; return (function () { eval('var x=5'); return (function () { eval(''); x++; return x; })() + ',' + x; })() + ',' + x; })()", "6,6,1")]
    // Coerced once, to a Number or a BigInt, and the postfix result is the coerced old value.
    [InlineData("(function () { var n = 0, x = 1; return (function () { eval('var x={ valueOf() { n++; return 7; } }'); var r = x++; return [r, x]; })() + ',' + x + ',' + n; })()", "7,8,1,1")]
    [InlineData("(function () { var n = 0, x = { valueOf() { n++; return 7; } }; return (function () { eval(''); var r = ++x; return [r, x]; })() + ',' + x + ',' + n; })()", "8,8,8,1")]
    [InlineData("(function () { var x = 1; return (function () { eval('var x=\"5\"'); var r = x++; return [typeof r, r, x]; })(); })()", "number,5,6")]
    [InlineData("(function () { var x = 1; return (function () { eval('var x=5n'); var r = x--; return [typeof r, r, typeof x, x]; })(); })()", "bigint,5,bigint,4")]
    // The outer binding's own errors stay: a constant, and a binding before its declaration.
    [InlineData("(function () { const x = 1; try { (function () { eval(''); x++; })(); } catch (e) { return e.name + x; } })()", "TypeError1")]
    [InlineData("(function () { try { (function () { eval(''); x++; })(); } catch (e) { var n = e.name; } let x = 1; return n + x; })()", "ReferenceError1")]
    // A global an eval introduced and a `delete` removed.
    [InlineData("(0, eval)('var g = 1'); var step = (function () { eval(''); return () => g++; })(); step(); delete globalThis.g; try { step(); } catch (e) { e.name; }", "ReferenceError")]
    public void An_Update_Beside_A_Direct_Eval_Follows_The_Specification(string source, string expected)
        => Assert.Equal(expected, Run(source));

    [Theory]
    [InlineData("arguments++", "5,6,3", "3,4,4")]
    [InlineData("++arguments", "6,6,3", "4,4,4")]
    [InlineData("arguments--", "5,4,3", "3,2,2")]
    [InlineData("--arguments", "4,4,3", "2,2,2")]
    public void An_Update_Of_Arguments_Crosses_An_Arrow_As_Any_Name_Does(string update, string introduced, string forwarded)
    {
        Assert.Equal(introduced, Run($"(function () {{ arguments = 3; return (() => {{ eval('var arguments=5'); var r = {update}; return [r, arguments]; }})() + ',' + arguments; }})()"));
        Assert.Equal(introduced, Run($"(function () {{ arguments = 3; return (() => {{ eval('var arguments=5'); return (() => {{ var r = {update}; return [r, arguments]; }})(); }})() + ',' + arguments; }})()"));
        Assert.Equal(introduced, Run($"(function () {{ arguments = 3; return ((p = eval('var arguments=5'), r = {update}) => [r, arguments])() + ',' + arguments; }})()"));
        Assert.Equal(forwarded, Run($"(function () {{ arguments = 3; return (() => {{ eval(''); var r = {update}; return [r, arguments]; }})() + ',' + arguments; }})()"));
        // In the function that has the arguments object, the eval's var is that binding.
        Assert.Equal(introduced[..3], Run($"(function () {{ eval('var arguments=5'); var r = {update}; return [r, arguments]; }})()"));
    }
}
