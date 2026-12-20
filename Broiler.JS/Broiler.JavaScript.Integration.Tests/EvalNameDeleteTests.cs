using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// <c>delete</c> of a name a sloppy direct eval introduced removes the eval's binding (ECMA-262 13.5.1.2 and 19.2.1.3), and the
/// name is then the one outside the function again. It answered for the outer binding, whether or not the eval had introduced
/// the name.
/// </summary>
public class EvalNameDeleteTests
{
    private static string Run(string source)
    {
        using var context = new JSContext();
        return context.Eval(source).ToString();
    }

    [Theory]
    [InlineData("eval('var x=2'); return (delete x) + ',' + x;", "true,1")]
    [InlineData("eval('function x(){}'); return (delete x) + ',' + x;", "true,1")]
    [InlineData("eval('{ function x(){} }'); return (delete x) + ',' + x;", "true,1")]
    [InlineData("eval('var x=2'); return x + ',' + (delete x) + ',' + (delete x) + ',' + x;", "2,true,false,1")]
    [InlineData("eval('var x=2'); return (() => delete x)() + ',' + x;", "true,1")]
    [InlineData("eval('var x=2'); return (function () { return delete x; })() + ',' + x;", "true,1")]
    [InlineData("var d = () => delete x; var a = d(); eval('var x=2'); return a + ',' + d() + ',' + x;", "false,true,1")]
    [InlineData("eval('var x=2'); delete x; eval('var x=4'); return x + ',' + (delete x) + ',' + x;", "4,true,1")]
    // The nearest eval's binding is the one removed.
    [InlineData("eval('var x=2'); return (function () { eval('var x=3'); return (delete x) + ',' + x; })() + ',' + x;", "true,2,2")]
    [InlineData("eval('var x=2'); return (function () { eval(''); return (delete x) + ',' + x; })() + ',' + x;", "true,1,1")]
    // No eval has introduced the name, before or after another reference to it.
    [InlineData("eval(''); return (delete x) + ',' + x;", "false,1")]
    [InlineData("eval(''); return x + ',' + (delete x) + ',' + x;", "1,false,1")]
    public void The_Evals_Binding_Is_Removed(string body, string expected)
    {
        foreach (var function in new[] { $"(function () {{ {body} }})()", $"(() => {{ {body} }})()", $"(function* () {{ {body.Replace("return (function", "yield (function").Replace("return ", "yield ")} }})().next().value" })
        {
            if (function.Contains("function*") && body.Contains("function ()"))
                continue;

            foreach (var outer in new[] { "var x = 1;", "let x = 1;", "const x = 1;" })
                Assert.Equal(expected + ",1", Run($"(function () {{ {outer} return {function} + ',' + x; }})()"));

            Assert.Equal(expected + ",1", Run($"(function (x) {{ return {function} + ',' + x; }})(1)"));
            Assert.Equal(expected + ",1", Run($"var x = 1; {function} + ',' + x"));
            Assert.Equal(expected + ",1", Run($"let x = 1; {function} + ',' + x"));
        }
    }

    [Theory]
    // A deletable binding outside: a property of the global object, and a var of eval code.
    [InlineData("globalThis.x = 1; (function () { eval('var x=2'); return (delete x) + ',' + x + ',' + (delete x) + ',' + typeof x; })()", "true,1,true,undefined")]
    [InlineData("eval('var x=1'); (function () { eval(''); return x + ',' + (delete x) + ',' + typeof x; })()", "1,true,undefined")]
    [InlineData("(function () { return eval(\"var x=2; (function () { eval('var x=3'); return (delete x) + ',' + x + ',' + (delete x) + ',' + typeof x; })()\") + typeof x; })()", "true,2,true,undefinedundefined")]
    [InlineData("eval(\"let x=2; (function () { eval('var x=3'); return (delete x) + ',' + x + ',' + (delete x) + ',' + x; })()\")", "true,2,false,2")]
    // The function's own binding, and its name.
    [InlineData("(function () { var x = 1; eval('var x=2'); return (delete x) + ',' + x; })()", "false,2")]
    [InlineData("(function f() { eval('var f=3'); return (delete f) + ',' + (delete f) + ',' + typeof f; })()", "true,false,function")]
    // Each call has an eval binding of its own.
    [InlineData("(function () { var x = 1; function r(n, g) { eval('var x=' + n); if (n == 2) return r(3, () => (delete x) + ',' + x); return g() + ',' + x; } return r(2) + ',' + x; })()", "true,1,3,1")]
    public void What_Is_Outside_Decides_After_That(string source, string expected)
        => Assert.Equal(expected, Run(source));
}
