using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A <c>break</c> or <c>continue</c> in a generator or an async function leaves the blocks and loops between it and its
/// target as it does in an ordinary function, where they hold a <c>yield</c> or an <c>await</c> and where the condition
/// it stands under does (ECMA-262 14.7.1.1, 14.7.4.3 and 14.15.3).
/// </summary>
public class GeneratorLoopJumpsTests
{
    // `#` stands for the suspension, a prefix operator whose result is its operand: nothing in an ordinary function,
    // a yield (the driver sends each value back) or an await in the others.
    private static readonly (string Suspend, string Run)[] Kinds =
    [
        ("", "result = (function () { BODY })();"),
        ("yield", "{ let g = (function* () { BODY })(), s; do s = g.next(s && s.value); while (!s.done); result = s.value; }"),
        ("await", "(async function () { BODY })().then(v => { result = v; }, e => { result = 'rejected ' + e; });"),
        ("await", "(async () => { BODY })().then(v => { result = v; }, e => { result = 'rejected ' + e; });"),
        ("yield", DrainAsyncGenerator),
        ("await", DrainAsyncGenerator),
    ];

    private const string DrainAsyncGenerator =
        "(async () => { let g = (async function* () { BODY })(), s; do s = await g.next(s && s.value); while (!s.done); return s.value; })()"
        + ".then(v => { result = v; }, e => { result = 'rejected ' + e; });";

    private static void AssertInEveryKind(string loop, string expected)
    {
        foreach (var scriptHostMode in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHostMode });
            foreach (var (suspend, run) in Kinds)
            {
                // The count ends a loop that a wrong jump would make endless.
                var body = $"var r = [], n = 0; function t() {{ if (++n > 100) throw 'endless'; return true; }} {loop.Replace("#", suspend)}; return r.join();";
                var program = run.Replace("BODY", body);

                context.Eval("var result = '<unset>';");
                context.Execute(program);
                var actual = context.Eval("'' + result").ToString();
                Assert.True(expected == actual, $"Expected {expected}, got {actual} (ScriptHostMode {scriptHostMode}): {program}");
            }
        }
    }

    [Theory]
    [InlineData("continue o;", "00,a,10,a,20,a")]
    [InlineData("break o;", "00,a")]
    [InlineData("continue;", "00,a,02,a,e0,10,a,12,a,e1,20,a,22,a,e2")]
    [InlineData("break;", "00,a,e0,10,a,e1,20,a,e2")]
    public void A_Jump_Leaves_One_Or_Two_Loops(string jump, string expected)
    {
        (string Outer, string Inner)[] loops =
        [
            ("for (let i = 0; i < 3; i++)", "for (let j = 0; j < 3; j++)"),
            ("for (var i = 0; i < 3; i++)", "for (let j = 0; j < 3; j++)"),
            ("for (let i = 0; i < 3; i++)", "for (var j = 0; j < 3; j++)"),
            ("for (let i = 0; i < 3; i++)", "for (const j of [0, 1, 2])"),
            ("for (const i in { 0: 0, 1: 0, 2: 0 })", "for (let j = 0; j < 3; j++)"),
        ];
        foreach (var (outer, inner) in loops)
            AssertInEveryKind($"o: {outer} {{ {inner} {{ t(); (# 0); if (j == 1) {jump} r.push(i + '' + j, 'a'); }} r.push('e' + i); }}", expected);
    }

    [Theory]
    // Two and three finally blocks between the jump and its target, each run once, the inner one first.
    [InlineData("o: for (var i = 0; i < 3; i++) { try { try { (# 0); if (i == 1) continue o; r.push(i); } finally { r.push('f'); } } finally { r.push('g'); } }", "0,f,g,f,g,2,f,g")]
    [InlineData("o: for (var i = 0; i < 3; i++) { try { try { (# 0); if (i == 1) break o; r.push(i); } finally { r.push('f'); } } finally { r.push('g'); } }", "0,f,g,f,g")]
    [InlineData("for (var i = 0; i < 2; i++) { try { try { try { (# 0); if (i == 0) continue; } finally { (# 0); r.push('f'); } } finally { r.push('g'); } } finally { (# 0); r.push('h'); } r.push(i); }", "f,g,h,f,g,h,1")]
    [InlineData("o: { try { try { (# 0); if (t()) break o; } finally { r.push('f'); } } finally { r.push('g'); } r.push('x'); } r.push('y');", "f,g,y")]
    // The condition as an else branch, a nested if and a switch; a jump out of a catch; a return through the same blocks.
    [InlineData("o: for (let i = 0; i < 3; i++) { for (let j = 0; j < 3; j++) { (# 0); if (j == 0) r.push(i); else continue o; } }", "0,1,2")]
    [InlineData("o: for (let i = 0; i < 3; i++) { for (let j = 0; j < 3; j++) { (# 0); if (j > 0) { if (i == 1) break o; else continue o; } r.push(i); } }", "0,1")]
    [InlineData("o: for (let i = 0; i < 3; i++) { for (let j = 0; j < 3; j++) { (# 0); switch (j) { case 1: continue o; default: r.push(i + '' + j); } } }", "00,10,20")]
    [InlineData("o: for (let i = 0; i < 2; i++) { for (let j = 0; j < 2; j++) { (# 0); try { throw j; } catch (e) { if (e == 0) continue o; } finally { r.push(i); } } }", "0,1")]
    [InlineData("for (let i = 0; i < 3; i++) { for (let j = 0; j < 3; j++) { (# 0); if (j == 1) continue; if (i == 1) return r.join() + '!'; r.push(i + '' + j); } }", "00,02!")]
    // Three loops, and a jump out of each.
    [InlineData("a: for (let i = 0; i < 2; i++) b: for (let j = 0; j < 3; j++) for (let k = 0; k < 2; k++) { (# 0); r.push(i + '' + j + k); if (j == 0) continue b; if (i == 0) continue a; break a; }", "000,010,100,110")]
    [InlineData("var f = []; o: for (let i = 0; i < 2; i++) { for (let j = 0; j < 3; j++) { f.push(() => i + '' + j); (# 0); if (j == 1) continue o; } } r.push(f.map(g => g()));", "00,01,10,11")]
    public void A_Jump_Runs_What_It_Leaves(string loop, string expected)
        => AssertInEveryKind(loop, expected);

    [Theory]
    // The suspension in the test, alone, in a sequence and in a larger expression.
    [InlineData("for (let i = 0; (# 5), i < 3; i++) { r.push(i); }", "0,1,2")]
    [InlineData("for (let i = 0; # (i < 3); i++) { r.push(i); }", "0,1,2")]
    [InlineData("for (let i = 0; !((# i) >= 3); i++) { if (i == 1) continue; r.push(i); }", "0,2")]
    [InlineData("for (let i = 0; i < 3 && (# true); i++) { (# 0); r.push(i); }", "0,1,2")]
    [InlineData("for (let i = 0; i < (# 3); i += (# 1)) { if (i == 1) continue; r.push(i); }", "0,2")]
    [InlineData("for (var i = 0; (# i) < 3; i++) { if (i == 1) continue; r.push(i); }", "0,2")]
    [InlineData("o: for (let i = 0; (# i) < 3; i++) { for (let j = 0; (# j) < 3; j++) { if (j == 1) continue o; r.push(i + '' + j); } }", "00,10,20")]
    [InlineData("var f = []; for (let i = 0; (# i) < 3; i++) { f.push(() => i); } r.push(f.map(g => g()));", "0,1,2")]
    // And in the update.
    [InlineData("for (let i = 0; i < 3; (# 0), i++) { if (i == 1) continue; r.push(i); }", "0,2")]
    [InlineData("for (let i = 0; i < 3; i = (# i + 1)) { r.push(i); }", "0,1,2")]
    // The condition a jump stands under, without a loop's own test.
    [InlineData("for (var i = 0; ; i++) { if (# (i == 2)) break; r.push(i); }", "0,1")]
    [InlineData("var i = 0; while (t()) { if (!((# 5), ++i < 3)) break; if (# (i == 1)) continue; r.push(i); }", "2")]
    [InlineData("var i = 0; do { if (# (i == 1)) continue; r.push(i); } while ((# 0), ++i < 3)", "0,2")]
    public void A_Suspension_In_The_Condition_Decides_The_Jump(string loop, string expected)
        => AssertInEveryKind(loop, expected);
}
