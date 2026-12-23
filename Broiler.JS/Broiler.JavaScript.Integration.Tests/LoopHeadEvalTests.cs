using System.Collections.Generic;
using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A direct eval in the test or the update of a <c>for</c> loop with a <c>let</c> head reads and writes the running iteration's
/// variables, and no name there is taken from the body (milestone SJL-15.5, commit 9b; ECMA-262 14.7.4.3 and 14.7.4.4). Every loop is bounded by a
/// counter of its own, so that a wrong answer fails instead of never ending.
/// </summary>
public sealed class LoopHeadEvalTests
{
    public static IEnumerable<object[]> Loops()
    {
        // The update writes or reads the loop's variable.
        yield return ["for (let i = 0, k = 0; i < 3 && k++ < 6; eval('i++')) a.push(i);", "0,1,2"];
        yield return ["for (let i = 0; i < 4; i += eval('i + 1')) a.push(i);", "0,1,3"];
        yield return ["for (let i = 0; i < 3; i++, eval('a.push(i)'));", "1,2,3"];
        yield return ["for (let i = 0, k = 0; i < 3 && k++ < 6; (eval)('i++')) a.push(i);", "0,1,2"];
        yield return ["for (let [i] = [0], k = 0; i < 3 && k++ < 6; eval('i++')) a.push(i);", "0,1,2"];
        yield return ["for (let i = 0, j = 0, k = 0; i < 3 && k++ < 6; eval('i++'), j += i) a.push(j);", "0,1,3"];
        // Each iteration has variables of its own.
        yield return ["for (let i = 0, k = 0; i < 3 && k++ < 6; eval('i++')) f.push(() => i);", "0,1,2"];
        yield return ["for (let i = 0; i < 3; i++, f.push(eval('() => i')));", "1,2,3"];
        // The body is left early.
        yield return ["for (let i = 0, k = 0; i < 3 && k++ < 6; eval('i++')) { if (i == 1) continue; a.push(i); }", "0,2"];
        yield return ["x: for (let i = 0, k = 0; i < 3 && k++ < 6; eval('i++')) { for (;;) { a.push(i); continue x; } }", "0,1,2"];
        // The body declares a name the eval reads.
        yield return ["var n = 3; for (let i = 0, k = 0; i < 3 && k++ < 6; eval('i++, a.push(n)')) { const n = 7; a.push(i + n); }", "7,3,8,3,9,3"];
        yield return ["for (let i = 0, k = 0; i < 3 && k++ < 6; eval('i++')) { let i = 9; a.push(i); }", "9,9,9"];
        yield return ["var n = 3; for (let i = 0; eval('i < n'); i++) { const n = 7; a.push(i + n); if (i > 5) break; }", "7,8,9"];
        yield return ["var n = 3; for (let i = 0; eval('typeof n') == 'number' && i < 2; i++) { class n {} a.push(typeof n); }", "function,function"];
        // The name the body also declares stands where a declarator, a pattern's default or a `switch` case holds it.
        yield return ["var n = 3; for (let i = 0; (() => { var q = n; return i < q; })(); i++) { const n = 7; a.push(i + n); if (i > 5) break; }", "7,8,9"];
        yield return ["var n = 3; for (let i = 0; (() => { var q = eval('n'); return i < q; })(); i++) { const n = 7; a.push(i + n); if (i > 5) break; }", "7,8,9"];
        yield return ["var n = 3; for (let i = 0; (() => { switch (1) { case 1: return i < n; } })(); i++) { const n = 7; a.push(i + n); if (i > 5) break; }", "7,8,9"];
        yield return ["var n = 3; for (let i = 0; i < 3; (({ z = n }) => { i++; a.push(z); })({})) { const n = 7; a.push(n); }", "7,3,7,3,7,3"];
        yield return ["var n = 3, z; for (let i = 0; ({ z = n } = {}), i < 2; i++) { const n = 7; a.push(z); }", "3,3"];
        yield return ["var z; for (let i = 0; i < 3; ({ z = eval('i') } = {}), i++, a.push(z));", "0,1,2"];
        // An indirect eval, and a name `eval` that is no call, change nothing.
        yield return ["for (let i = 0; i < 3; (0, eval)('1'), i++) a.push(i);", "0,1,2"];
        yield return ["for (let i = 0; i < 3; typeof eval, i++) f.push(() => i);", "0,1,2"];
    }

    [Theory]
    [MemberData(nameof(Loops))]
    public void The_eval_sees_the_iteration(string loop, string expected)
    {
        const string Start = "var a = [], f = []; ";
        const string End = " return a.concat(f.map(g => g())).join();";
        using var context = new JSContext();
        Assert.Equal(expected, context.Eval("(function () { " + Start + loop + End + " })()").ToString());
        Assert.Equal(expected, context.Eval("(function () { 'use strict'; " + Start + loop + End + " })()").ToString());
        Assert.Equal(expected, context.Eval("(function* () { " + Start + loop + End + " })().next().value").ToString());
        Assert.Equal(expected, context.Eval(Start + loop + " a.concat(f.map(g => g())).join()").ToString());
    }

    /// <summary>The loop's completion value stays its body's, not the update's.</summary>
    [Fact]
    public void The_update_is_no_part_of_the_completion_value()
    {
        using var context = new JSContext();
        Assert.Equal("20", context.Eval("eval(\"for (let i = 0, k = 0; i < 3 && k++ < 6; eval('i++')) i * 10\")").ToString());
    }
}
