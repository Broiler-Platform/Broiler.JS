using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A logical assignment names the function it stores only where its right side is an anonymous function definition and its
/// target an unparenthesised name (ECMA-262 13.15.2), as a plain assignment does. Storing any other unnamed function named it
/// after the variable (milestone SJL-15.5, answer 198a).
/// </summary>
public class LogicalAssignmentNameTests
{
    [Theory]
    [InlineData("(0, function () { })")]
    [InlineData("[() => { }][0]")]
    [InlineData("true ? class { } : 0")]
    [InlineData("(() => () => { })()")]
    public void Another_Expressions_Function_Keeps_No_Name(string right)
    {
        foreach (var assignment in new[] { "x = undefined; x ??= ", "x = 0; x ||= ", "x = 1; x &&= " })
            AssertName("", assignment + right);
    }

    [Theory]
    [InlineData("function () { }")]
    [InlineData("() => { }")]
    [InlineData("class { }")]
    public void A_Definition_Is_Named_Unless_The_Target_Is_Parenthesised(string right)
    {
        AssertName("x", "x = undefined; x ??= " + right);
        AssertName("", "x = undefined; (x) ??= " + right);
        AssertName("", "x = 0; ((x)) ||= " + right);
    }

    [Fact]
    public void A_Function_With_A_Name_Keeps_It()
    {
        AssertName("n", "x = undefined; x ??= (0, function n() { })");
        AssertName("k", "x = undefined; x ??= (0, class { static name = 'k' })");
    }

    // The statement in each place a variable can be: the program's, a function's, a closure's, eval code's, one that a direct
    // eval declares or may hide, and beyond a `with`.
    private static void AssertName(string expected, string statement)
    {
        foreach (var source in new[]
        {
            "var x; " + statement + "; x.name",
            "let x; " + statement + "; x.name",
            "(function () { let x; " + statement + "; return x.name; })()",
            "(function () { var x; (() => { " + statement + "; })(); return x.name; })()",
            "(function (x) { " + statement + "; return x.name; })()",
            "(function (s) { eval(s); " + statement + "; return x.name; })('var x')",
            "var x; (function (s) { eval(s); " + statement + "; return x.name; })('')",
            "(function () { var x; with ({}) { " + statement + "; } return x.name; })()",
            "(function () { return eval(\"var x; " + statement + "; x.name\"); })()",
            "with ({ x: 1 }) { " + statement + "; x.name; }",
        })
        {
            using var context = new JSContext();
            Assert.True(expected == context.Eval(source).ToString(), source);
        }
    }
}
