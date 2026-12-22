using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// An arrow has no arguments object, so a `var arguments` in its body is a variable of its own, hoisted to the body's start
/// like any other (ECMA-262 10.2.11): undefined until it is set, and apart from the enclosing function's object. The compiler
/// took it for the enclosing function's, wherever it was used before its declaration ran and inside a `with`.
/// </summary>
public class ArrowVarArgumentsTests
{
    [Theory]
    [InlineData("return (() => { var t = typeof arguments; var arguments = 1; return t; })();")]
    [InlineData("return (() => { if (false) { var arguments; } return typeof arguments; })();")]
    [InlineData("return (() => { var f = () => typeof arguments; var t = f(); var arguments = 1; return t; })();")]
    [InlineData("return ((b = 1) => { return typeof arguments; var arguments; })();")]
    [InlineData("return (() => (() => { return typeof arguments; var arguments; })())();")]
    [InlineData("return (() => { return typeof arguments; for (var arguments of []) ; })();")]
    [InlineData("return (() => { return eval('typeof arguments'); var arguments; })();")]
    [InlineData("return (() => { with ({}) { return typeof arguments; } var arguments; })();")]
    [InlineData("with ({ arguments: 5 }) { return (() => { return typeof arguments; var arguments; })(); }")]
    [InlineData("var arguments = 3; return (() => { return typeof arguments; var arguments; })();")]
    public void It_Is_Undefined_Before_Its_Declaration(string body) => Assert.Equal("undefined", Run(body));

    [Theory]
    [InlineData("(() => { arguments = 7; var arguments; })(); return arguments[0];")]
    [InlineData("(() => { with ({}) { arguments = 7; } var arguments; })(); return arguments[0];")]
    [InlineData("(() => { with ({}) { var arguments = 7; } })(); return arguments[0];")]
    [InlineData("(() => { ({ arguments } = { arguments: 7 }); var arguments; })(); return arguments[0];")]
    [InlineData("(() => { eval('arguments = 7'); var arguments; })(); return arguments[0];")]
    [InlineData("try { (() => { arguments[0] = 1; var arguments; })(); } catch (e) { return a; }")]
    [InlineData("return (() => arguments[0])();")]
    [InlineData("return ((b = arguments[0]) => { var arguments; return b; })();")]
    public void The_Functions_Object_Is_Left_Alone(string body) => Assert.Equal("9", Run(body));

    [Theory]
    [InlineData("return (() => { var arguments = 5; with ({}) { return arguments; } })();", "5")]
    [InlineData("return (() => { var arguments = 1; with ({}) { arguments++; } return arguments; })();", "2")]
    [InlineData("return (() => { with ({ arguments: 7 }) { var arguments; return arguments; } })();", "7")]
    [InlineData("var o = { arguments: 7 }; var r = (() => { var arguments = 1; with (o) { arguments++; } return arguments; })(); return o.arguments + ',' + r;", "8,1")]
    [InlineData("{ let arguments = 5; with ({}) { arguments++; return arguments; } }", "6")]
    [InlineData("with ({ arguments: 7 }) { let arguments = 1; return arguments; }", "1")]
    public void A_With_Asks_Its_Object_First_And_Then_The_Nearest_Binding(string body, string expected) => Assert.Equal(expected, Run(body));

    private static string Run(string body)
    {
        using var context = new JSContext();
        return context.Eval("String((function (a) { " + body + " })(9))").ToString();
    }
}
