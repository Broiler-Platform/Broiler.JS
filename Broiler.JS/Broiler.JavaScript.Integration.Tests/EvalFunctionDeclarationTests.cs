using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A function a sloppy direct eval declares is a binding of the variable environment of the function that calls it (ECMA-262
/// 19.2.1.3 and, for a block-level function, B.3.2.3). It was copied, when the eval returned, to a binding of the same name
/// outside that function.
/// </summary>
public class EvalFunctionDeclarationTests
{
    private static string Run(string source)
    {
        using var context = new JSContext();
        return context.Eval(source).ToString();
    }

    public static TheoryData<string, string> Declarations()
    {
        var data = new TheoryData<string, string>();
        foreach (var (code, inside) in new[]
        {
            ("function x(){}", "function"),
            ("function* x(){}", "function"),
            ("async function x(){}", "function"),
            ("var x; function x(){}", "function"),
            // Annex B: a block, an if clause, a switch case and a label, run or not.
            ("{ function x(){} }", "function"),
            ("{ function x(){ x = 3 } x(); }", "function"),
            ("if (1) function x(){}", "function"),
            ("switch (1) { case 1: function x(){} }", "function"),
            ("l: { function x(){} }", "function"),
            ("if (0) function x(){}", "undefined"),
            ("if (0) { function x(){} }", "undefined"),
            // A block's generator has no binding outside the block, so the name is the outer one.
            ("{ function* x(){} }", "number"),
            ("{ async function x(){} }", "number"),
        })
            data.Add(code, inside);

        return data;
    }

    [Theory]
    [MemberData(nameof(Declarations))]
    public void The_Outer_Binding_Keeps_Its_Value(string code, string inside)
    {
        var call = $"eval('{code}');";
        foreach (var function in new[]
        {
            $"(function () {{ {call} return typeof x; }})()",
            $"(() => {{ {call} return typeof x; }})()",
            $"(function () {{ {call} return (() => typeof x)(); }})()",
            $"(function () {{ var f = () => typeof x; {call} return f(); }})()",
            $"(function (p = eval('{code}')) {{ return typeof x; }})()",
            $"(function () {{ eval(\"{call}\"); return typeof x; }})()",
            $"(function () {{ eval(\"1; {call} 2\"); return typeof x; }})()",
        })
        {
            foreach (var outer in new[] { "var x = 1;", "let x = 1;", "const x = 1;" })
                Assert.Equal(inside + ",1", Run($"(function () {{ {outer} return {function} + ',' + x; }})()"));

            Assert.Equal(inside + ",1,1", Run($"(function (x) {{ return {function} + ',' + x + ',' + arguments[0]; }})(1)"));
            Assert.Equal(inside + ",1,1", Run($"var x = 1; {function} + ',' + x + ',' + globalThis.x"));
            Assert.Equal(inside + ",1", Run($"let x = 1; {function} + ',' + x"));
            Assert.Equal(inside + ",1", Run($"const x = 1; {function} + ',' + x"));
        }

        // With no mention of the name in the function that calls the eval.
        Assert.Equal("1", Run($"(function () {{ var x = 1; (function () {{ {call} }})(); return String(x); }})()"));
        Assert.Equal("1", Run($"(function () {{ const x = 1; (function () {{ {call} }})(); return String(x); }})()"));
        Assert.Equal("false", Run($"(function () {{ {call} }})(); 'x' in globalThis"));
    }

    [Theory]
    // A function between the two, with an eval of its own or none.
    [InlineData("(function () { var x = 1; return (function () { return (function () { eval('function x(){}'); return typeof x; })() + ',' + x; })() + ',' + x; })()", "function,1,1")]
    [InlineData("(function () { var x = 1; return (function () { eval(''); return (function () { eval('function x(){}'); return typeof x; })() + ',' + x; })() + ',' + x; })()", "function,1,1")]
    [InlineData("(function () { eval('var x=2'); (function () { eval('function x(){}'); })(); return x; })()", "2")]
    [InlineData("(function () { eval('var x=2'); (function () { eval('{ function x(){} }'); })(); return x; })()", "2")]
    [InlineData("(function () { eval('var x=2'); (function () { eval('var x=3'); })(); return x; })()", "2")]
    [InlineData("(function () { var x = 1; return eval(\"(function () { eval('function x(){}'); return typeof x; })()\") + ',' + x; })()", "function,1")]
    // Writes and deletions after the declaration are the function's own.
    [InlineData("(function () { var x = 1; return (function () { eval('function x(){}'); x = 5; return x; })() + ',' + x; })()", "5,1")]
    [InlineData("(function () { var x = 1; return (function () { eval('function x(){ x = 3 }'); x(); return x; })() + ',' + x; })()", "3,1")]
    [InlineData("(function () { var x = 1; return (function () { eval('function x(){}'); eval('delete x'); return typeof x; })() + ',' + x; })()", "number,1")]
    [InlineData("(function () { var x = 1; return (function () { eval('var x=2'); eval('delete x'); eval('function x(){}'); return typeof x; })() + ',' + x; })()", "function,1")]
    [InlineData("(function () { var x = 1; return (function () { eval('delete x; { function x(){} }'); return typeof x; })() + ',' + x; })()", "function,1")]
    // The eval throws after the declaration; a generator suspends over it.
    [InlineData("(function () { var x = 1; return (function () { try { eval('function x(){} throw 1'); } catch (e) {} return typeof x; })() + ',' + x; })()", "function,1")]
    [InlineData("(function () { var x = 1; var g = (function* () { eval('function x(){}'); yield 0; yield typeof x; })(); g.next(); return g.next().value + ',' + x; })()", "function,1")]
    public void The_Declaration_Goes_To_The_Nearest_Function(string source, string expected)
        => Assert.Equal(expected, Run(source));

    [Theory]
    // The calling function's own binding is the one declared: its value stays until the declaration sets it.
    [InlineData("(function () { var x = 1; eval('function x(){}'); return typeof x; })()", "function")]
    [InlineData("(function () { var x = 1; eval('{ function x(){} }'); return typeof x; })()", "function")]
    [InlineData("(function (x) { eval('function x(){}'); return typeof x + ',' + typeof arguments[0]; })(1)", "function,function")]
    [InlineData("(function (x) { eval('{ function x(){} }'); return typeof x + ',' + typeof arguments[0]; })(1)", "function,function")]
    [InlineData("(function (x) { eval('var x=2'); return x + ',' + arguments[0]; })(1)", "2,2")]
    [InlineData("(function (x) { eval('var x'); return x; })(1)", "1")]
    [InlineData("(function () { var x = 5; return eval('var b=x; { function x(){} } b') + typeof x; })()", "5function")]
    [InlineData("(function (x) { return eval('var b=x; switch (1) { case 1: function x(){} } b') + typeof x; })(5)", "5function")]
    // From an eval inside the eval code as well.
    [InlineData("(function () { var x = 1; eval(\"1; eval('function x(){}')\"); return typeof x; })()", "function")]
    [InlineData("(function (x) { eval(\"1; eval('{ function x(){} }')\"); return typeof x; })(1)", "function")]
    [InlineData("(function () { var x = 1; eval(\"1; eval('var x=2')\"); return x; })()", "2")]
    // A lexical binding of the function blocks the Annex B one.
    [InlineData("(function () { let x = 1; eval('{ function x(){} }'); return typeof x; })()", "number")]
    public void The_Calling_Functions_Own_Binding_Is_Reused(string source, string expected)
        => Assert.Equal(expected, Run(source));

    [Theory]
    [InlineData("function x(){}")]
    [InlineData("{ function x(){} }")]
    [InlineData("if (1) function x(){}")]
    public void A_Catch_Parameter_Keeps_Its_Value(string code)
        => Assert.Equal("number,function,1", Run($"(function () {{ var x = 1; return (function () {{ var r; try {{ throw 2; }} catch (x) {{ eval('{code}'); r = typeof x; }} return r + ',' + typeof x; }})() + ',' + x; }})()"));
}
