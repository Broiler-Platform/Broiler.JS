using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A logical assignment that does not assign stores nothing (milestone SJL-15.5, commit 9h; ECMA-262 13.15.2), where the name is
/// found at run time: a global, or a property of a <c>with</c> object.
/// </summary>
public sealed class LogicalAssignmentStoreTests
{
    [Theory]
    [InlineData("||=", "1", "1|get")]
    [InlineData("||=", "0", "2|get,right,set 2")]
    [InlineData("&&=", "0", "0|get")]
    [InlineData("&&=", "1", "2|get,right,set 2")]
    [InlineData("??=", "0", "0|get")]
    [InlineData("??=", "null", "2|get,right,set 2")]
    public void A_setter_runs_only_where_the_assignment_assigns(string @operator, string value, string expected)
    {
        var accessor = "{ configurable: true, get() { log.push('get'); return " + value + " }, set(v) { log.push('set ' + v) } }";
        var assignment = "x " + @operator + " (log.push('right'), 2)";
        foreach (var source in new[]
        {
            "Object.defineProperty(globalThis, 'x', " + accessor + "); var r = " + assignment + "; r + '|' + log",
            "var o = Object.defineProperty({}, 'x', " + accessor + "), r; with (o) { r = " + assignment + " } r + '|' + log",
            "var o = Object.defineProperty({}, 'x', " + accessor + "), r; (function () { with (o) { (() => { r = " + assignment + " })() } })(); r + '|' + log",
        })
        {
            using var context = new JSContext();
            Assert.Equal(expected, context.Eval("var log = []; " + source).ToString());
        }
    }

    [Theory]
    [InlineData("ro ||= 2", "1")]
    [InlineData("ro ??= 2", "1")]
    [InlineData("ro &&= 2", "TypeError")]
    public void A_read_only_global_throws_only_where_the_assignment_assigns(string assignment, string expected)
    {
        using var context = new JSContext();
        Assert.Equal(expected, context.Eval("Object.defineProperty(globalThis, 'ro', { value: 1 }); (function () { 'use strict'; try { return " + assignment + " } catch (e) { return e.name } })()").ToString());
    }

    /// <summary>A plain assignment resolves its target before its right side runs, nested ones too.</summary>
    [Theory]
    [InlineData("var o = {}; with (o) { late = (o.late = 1, 5) } o.late + ',' + late", "1,5")]
    [InlineData("var o = { a: 0 }; with (o) { a = (b = (c = 3)) } [o.a, b, c, 'b' in o].join()", "3,3,3,false")]
    [InlineData("var o = { b: 0 }; with (o) { a = (b = (c = 3)) } [a, o.b, c, 'a' in o].join()", "3,3,3,false")]
    [InlineData("var it = (function* () { g = yield 1; return g })(); it.next(); it.next(9).value + ',' + g", "9,9")]
    public void A_plain_assignment_keeps_its_target(string source, string expected)
    {
        using var context = new JSContext();
        Assert.Equal(expected, context.Eval(source).ToString());
    }
}
