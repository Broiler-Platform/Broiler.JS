using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A variable that sloppy eval code declares in a function can be deleted (ECMA-262 19.2.1.3), and its name then means what it
/// means outside it. The eval code itself found the removed variable, and threw a ReferenceError for <c>typeof</c> and for a
/// name bound further out (milestone SJL-15.5, answer 200a).
/// </summary>
public class EvalVariableRemovedByDeleteTests
{
    [Theory]
    [InlineData("var f = 1; delete f; r = typeof f", "undefined")]
    [InlineData("function f() { } delete f; r = typeof f", "undefined")]
    [InlineData("if (1) function f() { } delete f; r = typeof f", "undefined")]
    [InlineData("var f = 1; (() => { delete f; r = typeof f; })()", "undefined")]
    [InlineData("var f = 1; function g() { return typeof f; } delete f; r = g()", "undefined")]
    [InlineData("var f = 1; with ({}) { delete f; } r = typeof f", "undefined")]
    [InlineData("var f = 1; eval('delete f'); r = typeof f", "undefined")]
    [InlineData("var f = 1; delete f; try { f; } catch (e) { r = e.message; }", "f is not defined")]
    [InlineData("var f = 1; delete f; try { f += 1; } catch (e) { r = e.name; }", "ReferenceError")]
    [InlineData("var f = 1; delete f; (function () { 'use strict'; try { f = 2; } catch (e) { r = e.name; } })()", "ReferenceError")]
    [InlineData("var x = 1; delete x; r = x", "outer")]
    [InlineData("var x = 1; delete x; x = 2; r = [x, outerX()]", "2,2")]
    [InlineData("var x = 1; delete x; var x = 3; r = [x, outerX()]", "3,3")]
    [InlineData("var x = 1; delete x; [x] = [4]; r = [x, outerX()]", "4,4")]
    [InlineData("var x = 1; var h = () => x; delete x; r = h()", "outer")]
    [InlineData("var x = 1; r = [delete x, delete x]", "true,false")]
    [InlineData("var x = 1; x++; x *= 3; r = [x, outerX()]", "6,outer")]
    public void The_Name_Is_Looked_Up_Again(string code, string expected)
    {
        using var context = new JSContext();
        context.Eval("var r;");
        context.Eval("(function () { var x = 'outer'; function outerX() { return x; } (function () { eval(\"" + code + "\"); })(); })()");
        Assert.Equal(expected, context.Eval("String(r)").ToString());
    }

    // The textual site of a hoisted function, or of a block function, is no reference to its name.
    [Theory]
    [InlineData("delete f; function f() { } r = typeof f", "undefined")]
    [InlineData("delete f; { function f() { } } r = typeof f", "function")]
    public void A_Declaration_After_The_Delete(string code, string expected)
    {
        using var context = new JSContext();
        context.Eval("var r; (function () { eval(\"" + code + "\"); })()");
        Assert.Equal(expected, context.Eval("r").ToString());
        Assert.Equal("undefined", context.Eval("typeof f").ToString());
    }
}
