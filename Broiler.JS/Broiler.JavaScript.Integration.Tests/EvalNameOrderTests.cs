using Broiler.JavaScript.Compiler;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The variable a name in sloppy direct eval code resolves to where a declared variable and one that a direct eval introduced
/// in a function around it both have the name: the innermost (ECMA-262 9.1.2.1, 19.2.1.3), in a context with the default
/// options and in a script host's.
/// </summary>
public class EvalNameOrderTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            Assert.Equal(expected, context.Eval(source).ToString());
        }
    }

    [Theory]
    [InlineData("(function(){var x=100;return (function(){eval('var x=5');return ()=>eval('x')})()()})()", "5")]
    [InlineData("(function(){eval('var x=70');return (function(x){return eval('x')})(1)})()", "1")]
    [InlineData("(function(){eval('var x=70');return (function(){eval('var x=5');return ()=>eval('(()=>x)()')})()()})()", "5")]
    public void Eval_Code_Finds_The_Innermost_Variable(string source, string expected) => Check(expected, source);

    // Each operation, its result on a variable of value 5 that an eval introduced, and on a declared one of value 1.
    public static TheoryData<string, string, string> Operations => new()
    {
        { "x", "5", "1" },
        { "typeof x", "number", "number" },
        { "(x = 9, x)", "9", "9" },
        { "(x += 1, x)", "6", "2" },
        { "x++", "5", "1" },
        { "[delete x, typeof x].join()", "true,number", "false,number" },
        { "(() => x)()", "5", "1" },
        { "(() => { x = 9; return x })()", "9", "9" },
        { "(function () { return x })()", "5", "1" },
        { "eval('x')", "5", "1" },
        { "[(() => delete x)(), typeof x].join()", "true,number", "false,number" },
    };

    [Theory]
    [MemberData(nameof(Operations))]
    public void A_Variable_An_Eval_Introduced_Hides_One_Outside_Its_Function(string operation, string introduced, string declared)
    {
        _ = declared;
        var code = $"eval(\"{operation}\")";
        // Over a declared variable, and over one that an eval introduced; the outer one keeps its value.
        Check(introduced + ",100", $"(function () {{ var x = 100; var r = (function () {{ eval('var x=5'); return () => {code}; }})()(); return [r, x].join(); }})()");
        Check(introduced + ",70", $"(function () {{ eval('var x=70'); var r = (function () {{ eval('var x=5'); return () => {code}; }})()(); return [r, x].join(); }})()");
        // With one of each outside it.
        Check(introduced + ",1,70", $"(function () {{ eval('var x=70'); return (function (x) {{ var r = (function () {{ eval('var x=5'); return () => {code}; }})()(); return [r, x].join(); }})(1) + ',' + x; }})()");
        // In a function that eval code created, called after the functions around it have returned.
        Check(introduced, $"(function () {{ var x = 100; return (function () {{ eval('var x=5'); return eval(\"() => {operation}\"); }})(); }})()()");
    }

    [Theory]
    [MemberData(nameof(Operations))]
    public void A_Declared_Variable_Hides_One_An_Eval_Introduced_Outside_It(string operation, string introduced, string declared)
    {
        _ = introduced;
        var code = $"eval(\"{operation}\")";
        const string Start = "(function () { eval('var x=70'); var r; ";
        const string End = " return [r, x].join(); })()";
        var expected = declared + ",70";

        Check(expected, $"{Start}r = (function (x) {{ return {code}; }})(1);{End}");
        Check(expected, $"{Start}r = (function () {{ var x = 1; return {code}; }})();{End}");
        Check(expected, $"{Start}{{ let x = 1; r = {code}; }}{End}");
        Check(expected, $"{Start}try {{ throw 1; }} catch (x) {{ r = {code}; }}{End}");
        Check(declared, $"(function () {{ eval('var x=70'); return (function (x) {{ return eval(\"() => {operation}\"); }})(1); }})()()");
    }

    [Theory]
    [InlineData("return eval(\"eval('var x=2');x\")", "2,undefined")]
    [InlineData("return eval(\"eval('var x=2');eval('x')\")", "2,undefined")]
    [InlineData("eval(\"eval('var x=2')\");return x", "2,undefined")]
    [InlineData("return eval(\"(function(){eval('var x=2');return x})()+','+x\")", "2,1,undefined")]
    public void A_Var_In_A_Nested_Eval_Is_Assigned_To_The_Catch_Parameter(string body, string expected)
        => Check(expected, $"(function () {{ var r = (function () {{ try {{ throw 1; }} catch (x) {{ {body}; }} }})(); return r + ',' + typeof x; }})()");

    [Fact]
    public void The_Older_Execute_Overload_Still_Finds_The_Variables_It_Is_Given()
    {
        using var context = new JSContext();
        var undefined = context.Eval("undefined");
        var x = new JSVariable(context.Eval("4"), "x");
        JSVariable[] bindings = [new JSVariable(context.Eval("1"), "y"), x];
        var result = DirectEvalSupport.Execute(new Arguments(undefined, context.Eval("'x += y'")), context.IntrinsicEval, context, FrameToken.None,
            false, false, [], bindings, bindings, [], [], [], false, false, false, undefined, false, false, undefined, null, [], undefined, [], 0, false);

        Assert.Equal("5", result.ToString());
        Assert.Equal("5", x.Value.ToString());
    }
}
