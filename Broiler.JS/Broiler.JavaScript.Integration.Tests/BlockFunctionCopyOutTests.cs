using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// Whether a block's function also sets the variable of its name around the block (ECMA-262 B.3.2): it does where a `var` in
/// its place would be no early error. The compiler asked its own scopes, which took a function declared at the top level of a
/// function's body for a binding that blocks it, and a function of the enclosing block for one that does not.
/// </summary>
public class BlockFunctionCopyOutTests
{
    [Theory]
    [InlineData("function f() { return 1; } { function f() { return 2; } } return f();")]
    [InlineData("{ function f() { return 2; } } function f() { return 1; } return f();")]
    [InlineData("function f() { return 1; } { { function f() { return 2; } } } return f();")]
    [InlineData("function f() { return 1; } if (true) function f() { return 2; } return f();")]
    [InlineData("function f() { return 1; } switch (1) { case 1: function f() { return 2; } } return f();")]
    [InlineData("function f() { return 1; } { function f() { return 2; } } return (() => f())();")]
    [InlineData("return eval('function f() { return 1; } { function f() { return 2; } } f()');")]
    public void A_Block_Function_Replaces_The_Bodys_Function(string body) => Assert.Equal("2", Run(body));

    [Theory]
    [InlineData("var r; { function f() { return 1; } { function f() { return 2; } } r = f(); } return r;")]
    [InlineData("var r; { function f() { return 1; } { { function f() { return 2; } } } r = f(); } return r;")]
    [InlineData("var r; { function f() { return 1; } if (true) function f() { return 2; } r = f(); } return r;")]
    [InlineData("var r; { function f() { return 1; } { function f() { return 2; } } } return f();")]
    [InlineData("var r; { function* f() { yield 1; } { function f() { return 2; } } r = f().next().value; } return r;")]
    [InlineData("var r; switch (1) { case 1: function f() { return 1; } { function f() { return 2; } } r = f(); } return r;")]
    [InlineData("return eval('var r; { function f() { return 1; } { function f() { return 2; } } r = f(); } r');")]
    public void A_Nested_Block_Function_Leaves_The_Enclosing_Blocks_Function(string body)
    {
        Assert.Equal("1", Run(body));
        Assert.Equal("1", Run("return (() => { " + body + " })();"));
    }

    // A let or a parameter pattern of the caller, which only the compiler's scopes know in eval code, still blocks it.
    [Theory]
    [InlineData("{ let f = 1; { function f() { } } return f; }")]
    [InlineData("let f = 1; { eval('{ function f() { } }'); } return f;")]
    [InlineData("return eval('let f = 1; { function f() { } } f');")]
    [InlineData("try { throw [1]; } catch ([f]) { eval('{ function f() { } }'); return f; }")]
    public void A_Lexical_Binding_Blocks_It(string body) => Assert.Equal("1", Run(body));

    [Fact]
    public void A_Scripts_Block_Functions_Follow_The_Same_Rule()
    {
        using var context = new JSContext();
        Assert.Equal("1,2", context.Eval(
            "var r; { function f() { return 1; } { function f() { return 2; } } r = f(); } function g() { return 1; } { function g() { return 2; } } [r, g()].join()").ToString());
    }

    private static string Run(string body)
    {
        using var context = new JSContext();
        return context.Eval("(function () { " + body + " })()").ToString();
    }
}
