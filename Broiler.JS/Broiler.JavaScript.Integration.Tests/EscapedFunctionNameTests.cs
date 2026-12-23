using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The <c>name</c> of a function whose BindingIdentifier is written with an escape is the identifier's StringValue (ECMA-262
/// 15.2.4 and 12.7.1.2). It was the first characters of the script, as many as the name has (milestone SJL-15.5, answer 195a).
/// </summary>
public class EscapedFunctionNameTests
{
    [Theory]
    [InlineData(@"function \u0061b() { } ab.name")]
    [InlineData(@"var pad = 1; function a\u{62}() { } ab.name")]
    [InlineData(@"(function \u0061b() { }).name")]
    [InlineData(@"function* \u0061b() { } ab.name")]
    [InlineData(@"async function \u0061b() { } ab.name")]
    [InlineData(@"async function* \u0061b() { } ab.name")]
    [InlineData(@"(function () { function \u0061b() { } return ab.name })()")]
    [InlineData(@"(function () { { function \u0061b() { } } return ab.name })()")]
    [InlineData(@"(0, eval)('function \\u0061b() { } ab.name')")]
    [InlineData(@"(function () { return eval('function \\u0061b() { } ab.name') })()")]
    [InlineData(@"(function \u0061b() { return ab.name })()")]
    public void An_Escaped_Name_Is_The_Cooked_Name(string source)
    {
        using var context = new JSContext();
        Assert.Equal("ab", context.Eval(source).ToString());
    }

    [Fact]
    public void The_Source_Text_Keeps_The_Escape()
    {
        using var context = new JSContext();
        Assert.Equal(@"function \u0061b() { }", context.Eval(@"function \u0061b() { } ab.toString()").ToString());
    }
}
