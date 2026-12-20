using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// Each iteration of a loop has its own bindings for the closures created in it, where the iteration suspends at a
/// <c>yield</c> or an <c>await</c> as where it does not (ECMA-262 14.7.4.4, 14.7.5.7 and 14.2.2).
/// </summary>
public class GeneratorLoopBindingsTests
{
    // A loop's `#` stands for the suspension: a plain 0 in an ordinary function, a yield or an await in the others.
    private static readonly (string Suspend, string Run)[] Kinds =
    [
        ("0", "result = (function () { BODY })();"),
        ("yield 0", "{ let g = (function* () { BODY })(), s; do s = g.next(); while (!s.done); result = s.value; }"),
        ("await 0", "(async function () { BODY })().then(v => { result = v; }, e => { result = 'rejected ' + e; });"),
        ("await 0", "(async () => { BODY })().then(v => { result = v; }, e => { result = 'rejected ' + e; });"),
        ("yield 0", DrainAsyncGenerator),
        ("await 0", DrainAsyncGenerator),
    ];

    private const string DrainAsyncGenerator =
        "(async () => { let g = (async function* () { BODY })(), s; do s = await g.next(); while (!s.done); return s.value; })()"
        + ".then(v => { result = v; }, e => { result = 'rejected ' + e; });";

    private static void AssertInEveryKind(string loop, string expected)
    {
        foreach (var scriptHostMode in new[] { false, true })
        {
            foreach (var (suspend, run) in Kinds)
            {
                var body = $"var r = []; {loop.Replace("#", suspend)}; return r.map(f => f()).join();";
                var program = run.Replace("BODY", body);

                using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHostMode });
                context.Eval("var result = '<unset>';");
                context.Execute(program);
                var actual = context.Eval("'' + result").ToString();
                Assert.True(expected == actual, $"Expected {expected}, got {actual} (ScriptHostMode {scriptHostMode}): {program}");
            }
        }
    }

    [Theory]
    [InlineData("for (let i = 0; i < 3; i++) { r.push(() => i); #; }", "0,1,2")]
    [InlineData("for (let i = 0; i < 3; i++) { #; r.push(() => i); }", "0,1,2")]
    // Suspended in some iterations only, and left or continued from within.
    [InlineData("for (let i = 0; i < 3; i++) { r.push(() => i); if (i == 1) { #; } }", "0,1,2")]
    [InlineData("for (let i = 0; i < 4; i++) { r.push(() => i); if (i % 2) { #; continue; } #; }", "0,1,2,3")]
    [InlineData("for (let i = 0; ; i++) { r.push(() => i); #; if (i == 2) break; }", "0,1,2")]
    // What the body assigns is the iteration's, and reaches the next one's copy.
    [InlineData("for (let i = 0; i < 6; i++) { r.push(() => i); #; i++; }", "1,3,5")]
    [InlineData("for (let i = 0; i < 3; ) { r.push(() => i); #; i++; }", "1,2,3")]
    [InlineData("for (let i = 0, j = 9; i < 3; i++, j--) { r.push(() => i + ':' + j); #; }", "0:9,1:8,2:7")]
    [InlineData("for (let [a, b] = [0, 5]; a < 3; a++, b--) { #; r.push(() => a + ':' + b); }", "0:5,1:4,2:3")]
    public void A_For_Loops_Body_Closes_Over_Its_Iterations_Binding(string loop, string expected)
        => AssertInEveryKind(loop, expected);

    [Theory]
    [InlineData("for (let i = 0; r.push(() => i), i < 3; i++) { #; }", "0,1,2,3")]
    [InlineData("for (let i = 0; i < 3; r.push(() => i), i++) { #; }", "1,2,3")]
    [InlineData("for (let i = 0, f = () => i; i < 3; i++) { r.push(f); #; r.push(() => i); }", "0,0,0,1,0,2")]
    public void A_For_Loops_Head_Closes_Over_Its_Iterations_Binding(string loop, string expected)
        => AssertInEveryKind(loop, expected);

    [Theory]
    [InlineData("for (let x of [1, 2, 3]) { r.push(() => x); #; }", "1,2,3")]
    [InlineData("for (const x of [1, 2, 3]) { #; r.push(() => x); }", "1,2,3")]
    [InlineData("for (const [a, { b }] of [[1, { b: 2 }], [3, { b: 4 }]]) { #; r.push(() => a + ':' + b); }", "1:2,3:4")]
    [InlineData("for (let k in { a: 1, b: 2 }) { r.push(() => k); #; }", "a,b")]
    [InlineData("for (const k in { a: 1, b: 2 }) { #; r.push(() => k); }", "a,b")]
    public void A_For_Of_Or_For_In_Loop_Closes_Over_Its_Iterations_Binding(string loop, string expected)
        => AssertInEveryKind(loop, expected);

    [Theory]
    [InlineData("for (var i = 0; i < 3; i++) { let y = i; r.push(() => y); #; }", "0,1,2")]
    [InlineData("for (var i = 0; i < 3; i++) { #; const y = i; r.push(() => y); }", "0,1,2")]
    [InlineData("var i = 0; while (i < 3) { let y = i++; r.push(() => y); #; }", "0,1,2")]
    [InlineData("var i = 0; do { let y = i++; #; r.push(() => y); } while (i < 3)", "0,1,2")]
    [InlineData("for (var i = 0; i < 2; i++) { { let y = i; #; { let z = i * 2; r.push(() => y + ':' + z); #; } } }", "0:0,1:2")]
    [InlineData("for (var i = 0; i < 2; i++) { switch (0) { default: let y = i; #; r.push(() => y); } }", "0,1")]
    [InlineData("for (var i = 0; i < 2; i++) { try { throw i; } catch (e) { r.push(() => e); #; } }", "0,1")]
    [InlineData("for (var i = 0; i < 2; i++) { try { let y = i; r.push(() => y); #; } finally { let z = -i; r.push(() => z); #; } }", "0,0,1,-1")]
    [InlineData("for (let i = 0; i < 2; i++) { function g() { return i; } #; r.push(g); }", "0,1")]
    [InlineData("for (let i = 0; i < 2; i++) { class C { m() { return C === this.constructor ? i : 'x'; } } #; r.push(() => new C().m()); }", "0,1")]
    // A binding without an initializer starts undefined in each iteration, and one read too early is in its dead zone.
    [InlineData("for (var i = 0; i < 3; i++) { let y; r.push(() => '' + y); #; if (i == 1) y = i; }", "undefined,1,undefined")]
    [InlineData("for (var i = 0; i < 2; i++) { let g = () => y; try { g(); } catch (e) { r.push(() => e.name); } #; let y = i; r.push(g); }", "ReferenceError,0,ReferenceError,1")]
    public void A_Block_In_A_Loop_Makes_New_Bindings_Each_Time(string loop, string expected)
        => AssertInEveryKind(loop, expected);

    [Theory]
    // Closures of one iteration share its binding, and see what the body writes after a suspension.
    [InlineData("for (let i = 0; i < 2; i++) { let n = 0; r.push(() => ++n, () => n); #; n += 10; }", "11,11,11,11")]
    [InlineData("for (let i = 0; i < 3; i++) { let inc = () => { i += 1; }; r.push(() => i); #; if (i == 1) inc(); #; }", "0,2")]
    // A binding from outside the loop stays one binding.
    [InlineData("let o = 0; for (let i = 0; i < 2; i++) { o++; r.push(() => o + ':' + i); #; } o = 9;", "9:0,9:1")]
    [InlineData("let o = 1; r.push(() => o); #; o = 2; { let o = 5; r.push(() => o); #; o = 6; }", "2,6")]
    public void Closures_Of_One_Iteration_Share_Its_Binding(string loop, string expected)
        => AssertInEveryKind(loop, expected);

    [Theory]
    [InlineData("[...(function* () { for (let i = 0; i < 3; i++) yield () => i; })()].map(f => f()).join()", "0,1,2")]
    // Two generators of one function, stepped in turn, and one that recurs.
    [InlineData("function* g() { for (let i = 0; i < 2; i++) yield () => i; } var a = g(), b = g(), r = [a.next(), b.next(), a.next(), b.next()]; r.map(s => s.value()).join()", "0,0,1,1")]
    [InlineData("function* g(n) { for (let i = 0; i < n; i++) { if (i) yield* g(i); yield () => n + ':' + i; } } [...g(3)].map(f => f()).join()", "3:0,1:0,3:1,2:0,1:0,2:1,3:2")]
    public void A_Yielded_Closure_Keeps_Its_Iterations_Binding(string program, string expected)
    {
        foreach (var scriptHostMode in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHostMode });
            Assert.Equal(expected, context.Eval(program).ToString());
        }
    }

    [Theory]
    [InlineData("for await (const x of [1, 2, 3]) r.push(() => x);", "1,2,3")]
    [InlineData("for (let i = 0; i < 2; i++) { await using u = { i, async [Symbol.asyncDispose]() { this.d = 1; } }; r.push(() => u.i + ':' + u.d); }", "0:1,1:1")]
    public void An_Await_The_Loop_Makes_Itself_Keeps_The_Iterations_Binding(string loop, string expected)
    {
        foreach (var scriptHostMode in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHostMode });
            context.Eval("var result = '<unset>';");
            context.Execute($"(async () => {{ var r = []; {loop} return r.map(f => f()).join(); }})().then(v => {{ result = v; }}, e => {{ result = 'rejected ' + e; }});");
            Assert.Equal(expected, context.Eval("'' + result").ToString());
        }
    }
}
