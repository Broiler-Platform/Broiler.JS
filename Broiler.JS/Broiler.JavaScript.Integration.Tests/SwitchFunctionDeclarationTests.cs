using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A function a switch case declares is in the switch's own scope from the switch's entry, and reaches the function or script
/// around it when the declaration is evaluated (ECMA-262 14.12.4 and B.3.2). It was stored there at the switch's entry.
/// </summary>
public class SwitchFunctionDeclarationTests
{
    private static string Run(string source)
    {
        using var context = new JSContext();
        return context.Eval(source).ToString();
    }

    public static TheoryData<string, string> Switches() => new()
    {
        { "switch (1) { case 0: function x(){} }", "undefined" },
        { "switch (1) { case 1: function x(){} }", "function" },
        { "switch (1) { case 0: case 1: function x(){} }", "function" },
        { "switch (1) { case 0: function x(){} default: }", "undefined" },
        { "switch (1) { case 1: break; default: function x(){} }", "undefined" },
        { "switch (1) { default: function x(){} }", "function" },
        { "switch (1) { case 0: l: function x(){} }", "undefined" },
        { "switch (1) { case 1: l: m: function x(){} }", "function" },
        { "switch (1) { case 1: switch (2) { case 1: function x(){} } }", "undefined" },
        // The binding outside takes the switch's as it is when the declaration is evaluated.
        { "switch (1) { case 1: x = 3; function x(){} }", "number" },
        { "switch (1) { case 1: function x(){} x = 3; }", "function" },
        // No such binding for a generator or an async function.
        { "switch (1) { case 1: function* x(){} }", "undefined" },
        { "switch (1) { case 1: async function x(){} }", "undefined" },
    };

    [Theory]
    [MemberData(nameof(Switches))]
    public void The_Outer_Binding_Is_Set_At_The_Declaration(string code, string expected)
    {
        Assert.Equal(expected, Run($"(function () {{ {code} return typeof x; }})()"));
        Assert.Equal(expected, Run($"(() => {{ {code} return typeof x; }})()"));
        Assert.Equal(expected, Run($"(function* () {{ {code} yield typeof x; }})().next().value"));
        Assert.Equal(expected, Run($"{code} typeof x"));

        // As eval code, in a function and not.
        Assert.Equal(expected, Run($"(function () {{ eval('{code}'); return typeof x; }})()"));
        Assert.Equal(expected, Run($"eval('{code}'); typeof x"));
        Assert.Equal(expected, Run($"(0, eval)('{code}'); typeof x"));

        // A var of the function's keeps its value until then, and one outside the function altogether.
        var overVar = expected == "undefined" ? "number" : expected;
        Assert.Equal(overVar, Run($"(function () {{ var x = 1; {code} return typeof x; }})()"));
        Assert.Equal(overVar, Run($"(function () {{ var x = 1; eval('{code}'); return typeof x; }})()"));
        Assert.Equal("1", Run($"(function () {{ var x = 1; (function () {{ {code} }})(); return String(x); }})()"));
        Assert.Equal("1", Run($"(function () {{ let x = 1; {code} return String(x); }})()"));
    }

    [Theory]
    [InlineData("(function () { switch (1) { case 1: return typeof x; case 2: function x(){} } })()", "function")]
    [InlineData("(function () { switch (2) { case 2: return x(); case 1: function x(){ return 4; } } })()", "4")]
    [InlineData("(function () { switch (1) { case (typeof x == 'function' ? 1 : 0): return 'found'; case 2: function x(){} } })()", "found")]
    [InlineData("(function () { switch (1) { case 1: function x(){ return 1; } function x(){ return 2; } } return x(); })()", "2")]
    [InlineData("(function () { switch (1) { case 1: function x(){ x = 5; } x(); } return typeof x; })()", "function")]
    [InlineData("(function () { var r = []; for (var i = 0; i < 3; i++) { switch (i) { case 1: function x(){} } r.push(typeof x); } return r; })()", "undefined,function,function")]
    // A switch in a loop whose head binds per iteration, and in that loop's head.
    [InlineData("(function () { for (let i = 0; i < 2; i++) switch (i) { case 1: function x(){ return i; } } return x(); })()", "1")]
    [InlineData("(function () { for (let i = 0; (() => { switch (1) { case 1: function x(){ return i < 2; } return x(); } })(); i++) var r = i; return r; })()", "1")]
    // `arguments`, whose binding the function has of its own.
    [InlineData("(function () { switch (1) { case 0: function arguments(){} } return typeof arguments; })()", "object")]
    [InlineData("(function () { switch (1) { case 1: function arguments(){} } return typeof arguments; })()", "function")]
    [InlineData("(function () { 'use strict'; switch (1) { case 1: function x(){} } return typeof x; })()", "undefined")]
    // The completion value is not the function's.
    [InlineData("String(eval('switch (1) { case 1: 5; function x(){} }'))", "5")]
    [InlineData("String(eval('switch (1) { case 1: function x(){} }'))", "undefined")]
    // A block inside the switch has no outer binding for a name the switch declares.
    [InlineData("(function () { switch (1) { case 1: { function x(){ return 1; } } function x(){ return 2; } } return x(); })()", "2")]
    [InlineData("(function () { switch (1) { case 1: if (1) function x(){ return 1; } function x(){ return 2; } } return x(); })()", "2")]
    [InlineData("(function () { eval('switch (1) { case 1: { function x(){ return 1 } } function x(){ return 2 } }'); return x(); })()", "2")]
    // A catch parameter of the caller's.
    [InlineData("(function () { try { throw 2; } catch (x) { eval('switch (1) { case 1: function x(){} }'); var r = typeof x; } return r + typeof x; })()", "numberfunction")]
    public void The_Switch_Has_A_Scope_Of_Its_Own(string source, string expected)
        => Assert.Equal(expected, Run(source));

    [Theory]
    [InlineData("switch (1) { case 1: function x(){} }")]
    [InlineData("{ function x(){} }")]
    [InlineData("if (1) function x(){}")]
    public void A_Scripts_Lexical_Binding_Blocks_The_Outer_Binding(string code)
        => Assert.Equal("number,undefined", Run($"let x = 1; eval('{code}'); typeof x + ',' + typeof globalThis.x"));
}
