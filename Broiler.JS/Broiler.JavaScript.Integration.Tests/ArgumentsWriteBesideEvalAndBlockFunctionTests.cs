using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// Writes to <c>arguments</c> in a function with parameter expressions whose own body holds a sloppy direct eval and a block
/// function named <c>arguments</c> (ECMA-262 B.3.2.1 and 13.15.2, 13.15.5, 13.4.2 to 13.4.5). They failed to compile: "Assignment
/// target Call (BCallExpression) is not supported".
/// </summary>
public class ArgumentsWriteBesideEvalAndBlockFunctionTests
{
    private const string Block = "{ function arguments() {} }";

    // The kinds of function a body is put in, each with a parameter expression.
    private static readonly string[] Functions =
    [
        "(function (a = 1) {{ {0} }})(7, 8)",
        "(function (a = 1, q = () => arguments) {{ {0} }})(7)",
        "({{ m(a = 1) {{ {0} }} }}).m(7, 8)",
        "(function* (a = 1) {{ {0} }})(7, 8).next().value",
        "({{ *m(a = 1) {{ {0} }} }}).m(7, 8).next().value",
        // The whole body in an arrow function: one that holds the eval and the block function itself.
        "(function () {{ return ((a = 1) => {{ {0} }})(7, 8); }})()"
    ];

    private static void All(JSContext context, string expected, string body)
    {
        foreach (var function in Functions)
        {
            var source = string.Format(System.Globalization.CultureInfo.InvariantCulture, function, body);
            var actual = context.Eval(source).ToString();
            Assert.True(expected == actual, $"{source}: expected {expected}, got {actual}");
        }
    }

    [Theory]
    // The write, the value it gives and the one it leaves. The arguments object is no number, so a step of it gives NaN.
    [InlineData("r = (arguments = 1)", "1", "1")]
    [InlineData("r = (arguments = 1, arguments += 2)", "3", "3")]
    [InlineData("arguments = 2; r = (arguments &&= 4)", "4", "4")]
    [InlineData("arguments = null; r = (arguments ??= 4)", "4", "4")]
    [InlineData("r = ([arguments] = [5]); r = r.length", "1", "5")]
    [InlineData("r = ({ a: arguments } = { a: 6 }).a", "6", "6")]
    [InlineData("r = ({ a: [arguments = 7] } = { a: [] }); r = r.a.length", "0", "7")]
    [InlineData("for (arguments of [9]) r = 0", "0", "9")]
    [InlineData("r = arguments++", "NaN", "NaN")]
    [InlineData("r = ++arguments", "NaN", "NaN")]
    [InlineData("r = arguments--", "NaN", "NaN")]
    [InlineData("r = --arguments", "NaN", "NaN")]
    [InlineData("arguments = 1; r = arguments++", "1", "2")]
    [InlineData("arguments = 1; r = --arguments", "0", "0")]
    // In an arrow function inside, with and without an eval of its own, and in eval code.
    [InlineData("r = (() => arguments = 3)()", "3", "3")]
    [InlineData("(() => { [arguments] = [4]; })(); r = (() => arguments++)()", "4", "5")]
    [InlineData("r = (() => { eval(''); arguments = 3; return ++arguments; })()", "4", "4")]
    [InlineData("r = eval('arguments = 3')", "3", "3")]
    public void A_Write_Sets_The_Binding_The_Block_Function_Sets(string write, string result, string left)
    {
        using var context = new JSContext();
        foreach (var eval in new[] { "eval('');", "eval('var arguments = 5');" })
        {
            // A step of the 5 the eval's var leaves gives a number, unlike a step of the arguments object.
            if (eval.Contains('5', System.StringComparison.Ordinal) && result == "NaN")
                continue;

            All(context, $"{result},function", $"var r; {eval} {write}; {Block} return [r, typeof arguments].join();");
            All(context, $"{result},{left}", $"var r; {eval} {write}; return [r, arguments].join(); {Block}");
        }
    }

    [Theory]
    [InlineData("arguments = 1", "1")]
    [InlineData("arguments = 1; arguments += 2", "3")]
    [InlineData("[arguments] = [5]", "5")]
    [InlineData("({ a: arguments } = { a: 6 })", "6")]
    [InlineData("arguments++", "NaN")]
    [InlineData("--arguments", "NaN")]
    [InlineData("(() => { arguments = 3; arguments++; })()", "4")]
    public void A_Write_After_The_Block_Replaces_The_Function(string write, string left)
    {
        using var context = new JSContext();
        All(context, $"number,{left}", $"eval(''); {Block} {write}; return [typeof arguments, arguments].join();");
        All(context, $"number,{left}", $"eval('var arguments = 5'); {Block} {write}; return [typeof arguments, arguments].join();");
    }

    [Theory]
    [InlineData("arguments++", "5,6")]
    [InlineData("++arguments", "6,6")]
    [InlineData("arguments--", "5,4")]
    [InlineData("--arguments", "4,4")]
    [InlineData("arguments += 2", "7,7")]
    public void A_Write_Steps_The_Var_The_Eval_Declares(string write, string expected)
    {
        using var context = new JSContext();
        All(context, expected, $"eval('var arguments = 5'); var r = {write}; return [r, arguments].join(); {Block}");
    }

    [Theory]
    // The parameters' binding is another one: a closure in the parameter list keeps the arguments object.
    [InlineData("(function (a = 1, q = () => arguments.length) { eval(''); {B} arguments = 3; return q(); })(7)", "1")]
    [InlineData("(function (a = 1, q = () => arguments.length) { eval('var arguments = 5'); arguments = 3; {B} return q(); })(7)", "1")]
    // Inside the block the name is the block's own binding.
    [InlineData("(function (a = 1) { eval(''); { arguments = 3; function arguments() {} } return typeof arguments; })()", "number")]
    // Under a `with` its object's property comes first.
    [InlineData("(function (a = 1) { var o = { arguments: 8 }; eval(''); with (o) { arguments++; } {B} return o.arguments + typeof arguments; })()", "9function")]
    // An enclosing function's object, and a global of the name, stay.
    [InlineData("(function () { (function (a = 1) { eval(''); arguments = 3; {B} })(); return arguments.length; })(1, 2)", "2")]
    [InlineData("(function (a = 1) { eval(''); arguments = 3; {B} })(); typeof globalThis.arguments", "undefined")]
    public void A_Write_Leaves_The_Other_Bindings_Of_The_Name(string source, string expected)
    {
        using var context = new JSContext();
        Assert.Equal(expected, context.Eval(source.Replace("{B}", Block, System.StringComparison.Ordinal)).ToString());
    }
}
