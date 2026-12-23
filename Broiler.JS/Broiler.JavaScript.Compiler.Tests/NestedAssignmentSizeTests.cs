using System.Linq;
using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Compiler.Tests;

/// <summary>
/// The right side of an assignment to a name found at run time is compiled once (milestone SJL-15.5, commits 9c and 9h). It was compiled once for a <c>with</c> object and once without, so each level of nesting doubled the code: thirty levels
/// would not compile in any reasonable time.
/// </summary>
public sealed class NestedAssignmentSizeTests
{
    private const int Depth = 30;

    private static string Nested(string @operator)
        => string.Concat(Enumerable.Range(0, Depth).Select(i => "(v" + i + " " + @operator + " ")) + "1" + new string(')', Depth);

    private static string Declared(string value)
        => string.Concat(Enumerable.Range(0, Depth).Select(i => "globalThis.v" + i + " = " + value + "; "));

    [Theory]
    [InlineData("=", "7", "1")]
    [InlineData("+=", "1", "31")]
    [InlineData("*=", "2", "1073741824")]
    [InlineData("||=", "0", "1")]
    [InlineData("&&=", "1", "1")]
    [InlineData("??=", "null", "1")]
    public void Nested_assignments_to_global_names_compile(string @operator, string value, string expected)
    {
        using var context = new JSContext();
        context.Eval(Declared(value));
        Assert.Equal(expected, context.Eval("(function () { return " + Nested(@operator) + "; })()").ToString());
        Assert.Equal(expected, context.Eval("v0").ToString());
    }

    [Theory]
    [InlineData("=", "7", "1")]
    [InlineData("+=", "1", "31")]
    [InlineData("??=", "null", "1")]
    public void Nested_assignments_in_a_with_compile(string @operator, string value, string expected)
    {
        using var context = new JSContext();
        var names = string.Join(", ", Enumerable.Range(0, Depth).Select(i => "v" + i + ": " + value));
        Assert.Equal(expected, context.Eval("(function (o) { with (o) { " + Nested(@operator) + "; } return o.v0; })({ " + names + " })").ToString());
    }
}
