using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A name a sloppy direct eval introduced over an outer binding keeps its value across a later direct eval or <c>with</c>
/// statement of the function (ECMA-262 19.2.1.3 and 14.11.2: neither writes a binding on entry). Once the function had
/// mentioned the name, either one gave it the outer binding's value.
/// </summary>
public class EvalNameLaterEvalTests
{
    private static string Run(string source)
    {
        using var context = new JSContext();
        return context.Eval(source).ToString();
    }

    private static void RunOverEachBinding(string body, string expected)
    {
        // The last return is the function's own; one before it stands in eval code.
        var yielding = body.Insert(body.LastIndexOf("return ", StringComparison.Ordinal), "yield ").Replace("yield return ", "yield ");
        foreach (var function in new[] { $"(function () {{ {body} }})()", $"(() => {{ {body} }})()", $"({{ m() {{ {body} }} }}).m()", $"(function* () {{ {yielding} }})().next().value" })
        {
            foreach (var outer in new[] { "var x = 1;", "let x = 1;", "const x = 1;" })
                Assert.Equal(expected + ",1", Run($"(function () {{ {outer} return {function} + ',' + x; }})()"));

            Assert.Equal(expected + ",1", Run($"(function (x) {{ return {function} + ',' + x; }})(1)"));

            foreach (var outer in new[] { "var x = 1;", "let x = 1;", "const x = 1;", "globalThis.x = 1;" })
                Assert.Equal(expected + ",1", Run($"{outer} {function} + ',' + x"));
        }
    }

    [Theory]
    [InlineData("eval('var x=3'); return x + eval('x');", "6")]
    [InlineData("eval('var x=3'); x; eval(''); return x;", "3")]
    [InlineData("eval('var x=3'); return typeof x + eval('typeof x') + eval('x');", "numbernumber3")]
    [InlineData("eval('var x=3'); return x + eval(\"eval('x')\");", "6")]
    [InlineData("eval('function x(){ return 3 }'); return x() + eval('x()');", "6")]
    // The later eval assigns to the name or declares it again.
    [InlineData("eval('var x=3'); x; eval('x=7'); return x + ',' + eval('x');", "7,7")]
    [InlineData("eval('var x=3'); x; eval('x++'); eval('x+=2'); return x;", "6")]
    [InlineData("eval('var x=3'); x; eval('var x=8'); return x + ',' + eval('x');", "8,8")]
    [InlineData("eval('var x=3'); x; eval('var x'); return x + ',' + eval('x');", "3,3")]
    // The function itself assigns to it between the two.
    [InlineData("eval('var x=3'); x = 4; return x + eval('x');", "8")]
    [InlineData("eval('var x=3'); x++; return x + eval('x');", "8")]
    // Without an eval's binding the name is the outer one.
    [InlineData("eval(''); return x + eval('x');", "2")]
    [InlineData("eval('var x=3'); x; delete x; return x + eval('x');", "2")]
    public void A_Later_Eval_Keeps_The_Value(string body, string expected) => RunOverEachBinding(body, expected);

    [Theory]
    [InlineData("eval('var x=3'); x; with ({}) { } return x;", "3")]
    [InlineData("eval('var x=3'); x; with ({}) { x = 5; } return x + ',' + eval('x');", "5,5")]
    [InlineData("eval('var x=3'); x; with ({}) { eval('x=5'); } return x + ',' + eval('x');", "5,5")]
    [InlineData("eval('var x=3'); with ({}) { return x + eval('x'); }", "6")]
    [InlineData("eval('var x=3'); x; with ({ x: 8 }) { x = 9; } return x;", "3")]
    public void A_Later_With_Keeps_The_Value(string body, string expected) => RunOverEachBinding(body, expected);

    [Theory]
    [InlineData("eval('x=5'); return x;", "5,5")]
    [InlineData("x; eval('x=5'); return x + eval('x');", "10,5")]
    [InlineData("eval(''); with ({}) { x = 4; } return x;", "4,4")]
    public void An_Assignment_With_No_Binding_Of_The_Evals_Reaches_The_Outer_One(string body, string expected)
    {
        Assert.Equal(expected, Run($"(function () {{ var x = 1; return (function () {{ {body} }})() + ',' + x; }})()"));
        Assert.Equal(expected, Run($"(function (x) {{ return (() => {{ {body} }})() + ',' + x; }})(1)"));
    }

    [Theory]
    [InlineData("(function f() { eval('var f=3'); return f + eval('f'); })()", "6")]
    [InlineData("(function f() { eval('var f=3'); f; eval('f=7'); return f + ',' + eval('f'); })()", "7,7")]
    [InlineData("(function f() { eval('var f=3'); f; with ({}) { } return f + eval('f'); })()", "6")]
    [InlineData("(function f() { return (function () { eval('var f=3'); return f + eval('f'); })() + typeof f; })()", "6function")]
    public void The_Name_Of_A_Function_Expression_Is_Hidden_Too(string source, string expected)
        => Assert.Equal(expected, Run(source));
}
