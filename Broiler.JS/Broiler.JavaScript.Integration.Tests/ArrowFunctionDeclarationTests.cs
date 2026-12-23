using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A function declared at the top of an arrow function's body is a variable of the arrow alone (ECMA-262 10.2.11). In sloppy code it was
/// also stored in the function or script around the arrow, whose root scope the arrow shares in the compiler.
/// </summary>
public class ArrowFunctionDeclarationTests
{
    private static string Run(string source)
    {
        using var context = new JSContext();
        return context.Eval(source).ToString();
    }

    [Theory]
    [InlineData("(() => { function f() {} })(); 'f' in globalThis")]
    [InlineData("(p => { function f() {} })(); 'f' in globalThis")]
    [InlineData("(async () => { function f() {} })(); 'f' in globalThis")]
    [InlineData("(() => { (() => { function f() {} })(); })(); 'f' in globalThis")]
    [InlineData("{ (() => { function f() {} })(); } 'f' in globalThis")]
    [InlineData("(0, eval)('(() => { function f() {} })()'); 'f' in globalThis")]
    [InlineData("eval('(() => { function f() {} })()'); 'f' in globalThis")]
    [InlineData("(() => { eval('1'); function f() {} })(); 'f' in globalThis")]
    [InlineData("(() => { function arguments() {} })(); 'arguments' in globalThis")]
    [InlineData("((p = 1) => { function arguments() {} })(); 'arguments' in globalThis")]
    public void AScriptGetsNoGlobal(string source) => Assert.Equal("false", Run(source));

    [Theory]
    [InlineData("var f = 1; (() => { function f() {} })(); typeof f", "number")]
    [InlineData("function f() { return 1 } (() => { function f() { return 2 } })(); f()", "1")]
    [InlineData("(function (x) { (() => { function x() {} })(); return typeof x })(1)", "number")]
    [InlineData("(function (x) { (() => { function x() {} })(); return eval('typeof x') })(1)", "number")]
    [InlineData("(function () { (() => { function x() {} })(); return eval('typeof x') })()", "undefined")]
    [InlineData("(function () { eval('(() => { function x() {} })()'); return typeof x })()", "undefined")]
    [InlineData("(function () { (() => { function arguments() {} })(); return typeof arguments })()", "object")]
    [InlineData("(function () { ((p = 1) => { function arguments() {} })(); return typeof arguments })()", "object")]
    [InlineData("(function* (x) { (() => { function x() {} })(); yield typeof x })(1).next().value", "number")]
    [InlineData("({ m(x) { (() => { function x() {} })(); return typeof x } }).m(1)", "number")]
    [InlineData("var h = function g() { (() => { function g() {} })(); return g === h }; h()", "true")]
    public void TheVariableAroundTheArrowKeepsItsValue(string source, string expected) => Assert.Equal(expected, Run(source));

    [Theory]
    [InlineData("(x => { function x() {} return typeof x })(1)", "function")]
    [InlineData("((x, q = () => x) => { function x() {} return typeof x + q() })(1)", "function1")]
    [InlineData("(() => { x = 3; function x() {} return x })()", "3")]
    [InlineData("(() => { { function x() {} } return typeof x })()", "function")]
    [InlineData("(() => { { function arguments() {} } return typeof arguments })()", "function")]
    [InlineData("(() => { switch (1) { case 1: function x() {} } return typeof x })()", "function")]
    [InlineData("(() => { if (1) function x() {} return typeof x })()", "function")]
    [InlineData("(() => { { function x() { return 1 } } { function x() { return 2 } } return x() })()", "2")]
    public void TheArrowHasTheFunction(string source, string expected) => Assert.Equal(expected, Run(source));
}
