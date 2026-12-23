using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A direct eval among a function's parameters sees the function's <c>arguments</c> object, which exists before the first
/// parameter is bound (ECMA-262 10.2.11, step 22). It found none, since the binding was made with the body (milestone SJL-15.5,
/// answer 199a).
/// </summary>
public class ParameterEvalArgumentsTests
{
    [Theory]
    [InlineData("(function (a, b = eval('arguments[0]')) { return b; })(3)", "3")]
    [InlineData("(function (a, b = eval('arguments.length')) { var arguments = 5; return b + ',' + arguments; })(3)", "1,5")]
    [InlineData("(function (a = eval('typeof arguments')) { let arguments; return a; })()", "object")]
    [InlineData("(function (a = eval('typeof arguments')) { function arguments() { } return a + ',' + typeof arguments; })()", "object,function")]
    [InlineData("(function (a = eval('arguments = 3; 1')) { var arguments; return a + ',' + arguments; })()", "1,3")]
    [InlineData("(function (a, b = eval('arguments') === arguments) { return b; })(3)", "true")]
    [InlineData("(function (a, b = (() => eval('arguments[0]'))()) { return b; })(3)", "3")]
    [InlineData("(function (a, b = function () { return eval('arguments.length'); }()) { return b; })(3)", "0")]
    [InlineData("(function (a, [b = eval('arguments[0]')] = []) { return b; })(3)", "3")]
    [InlineData("(function (a, { [eval('arguments[0]')]: b } = { 3: 4 }) { return b; })(3)", "4")]
    [InlineData("(function (a, b = eval(\"eval('arguments[0]')\")) { return b; })(3)", "3")]
    [InlineData("(function (a, b = eval('arguments[0] = 9'), c = a) { return a + ',' + c; })(3)", "3,3")]
    [InlineData("(function (a, b = eval('arguments[0]')) { 'x'; return b; })(3)", "3")]
    [InlineData("({ m(a, b = eval('arguments[0]')) { return b; } }).m(3)", "3")]
    [InlineData("(function* (a, b = eval('arguments[0]')) { yield b; })(3).next().value", "3")]
    [InlineData("class A { } class B extends A { constructor(a, b = eval('arguments[0]')) { super(); this.b = b; } } new B(3).b", "3")]
    [InlineData("(function (arguments, b = eval('arguments')) { return b; })(3)", "3")]
    [InlineData("(function () { return (a = eval('arguments[0]')) => a; })(6)()", "6")]
    public void The_Eval_Sees_The_Functions_Arguments(string source, string expected)
    {
        using var context = new JSContext();
        Assert.Equal(expected, context.Eval(source).ToString());
    }
}
