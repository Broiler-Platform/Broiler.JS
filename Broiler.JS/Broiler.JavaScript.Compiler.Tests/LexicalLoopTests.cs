using System.Reflection;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.ExpressionCompiler.Expressions;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler.Tests;

/// <summary>
/// The loops whose head declares <c>let</c>, <c>const</c> or <c>using</c> variables, which the compiler lowers by a plan with
/// temporaries of its own (<c>FastCompiler.LoopPlan</c>): that they end, what they complete with, and the temporaries' names
/// (Broiler.VM's JSD-0080, decision D22).
/// </summary>
/// <remarks>
/// Until milestone SJL-15.5's commit 10b these tests, as <c>ForLoopPreparationTests</c>, also held the shape a pass of the compiler
/// gave the parser's tree, which that commit deleted with the pass.
/// </remarks>
public sealed class LexicalLoopTests
{
    /// <summary>
    /// A <c>continue</c> inside a <c>switch</c> inside a <c>let</c> loop whose body
    /// moves the binding and whose update does not. The body's copy back into the carrier must run on the
    /// <c>continue</c> path, in a <c>finally</c>; a search that missed the <c>switch</c> case's
    /// statements would put it after the body, where the <c>continue</c> skips it, and the loop would read
    /// its first value for ever. The guard turns that into a failure instead of a hang.
    /// </summary>
    [Theory]
    [InlineData("for (let i = 0; i < 5;) { if (++guard > 50) throw new Error('did not terminate'); i++; switch (i % 2) { case 0: continue; default: n++; } }", 3)]
    [InlineData("for (let i = 0; i < 3;) { if (++guard > 50) throw new Error('did not terminate'); i++; n++; switch (i) { default: continue; } }", 3)]
    [InlineData("outer: for (let i = 0; i < 3;) { if (++guard > 50) throw new Error('did not terminate'); i++; n++; switch (i) { case 1: continue outer; default: break; } }", 3)]
    [InlineData("for (let i = 0; i < 4;) { if (++guard > 50) throw new Error('did not terminate'); i++; for (const x of [1]) { switch (x) { default: if (i % 2) continue; } } n++; }", 4)]
    public void A_continue_inside_a_switch_inside_a_loop_terminates(string loop, int expected)
    {
        using var context = new JSContext();
        var result = context.Eval("var n = 0, guard = 0; " + loop + " n");
        Assert.Equal(expected.ToString(System.Globalization.CultureInfo.InvariantCulture), result.ToString());
    }

    /// <summary>
    /// The labels of a C-style <c>using</c> loop still label it inside the block that disposes of its head's resources, so
    /// <c>continue</c> can target each of them, and the resource is disposed of once, after the last iteration.
    /// </summary>
    [Fact]
    public void A_labelled_using_loop_continues_and_disposes_once()
    {
        using var context = new JSContext();
        var result = context.Eval("var log = []; A: B: for (using x = { [Symbol.dispose]() { log.push('d'); } }, n = null; log.length < 2; ) { log.push('b'); if (log.length % 2) continue A; else continue B; } log.join('')");
        Assert.Equal("bbd", result.ToString());
    }

    /// <summary>
    /// The temporaries' names (decision D22): <c>0:&lt;n&gt;</c> in a script, counted from 1 within the program, a loop after the
    /// loops inside it, whatever was compiled before; and no two of a program are alike.
    /// </summary>
    [Theory]
    [InlineData("for (let i = 0; i < 2; i++) { for (const x of [1]) {} } for (const k in {}) {}", new[] { "0:1", "0:2", "0:3" })]
    // Two carriers for a and b, one for m, and the flag of an update that holds a closure.
    [InlineData("for (let [a, b] = [1, 2]; a < b; a++) { } for (let m = 0; m < 1; m++, (() => m)) { }", new[] { "0:1", "0:2", "0:3", "0:4" })]
    // A C-style loop with a `const` head has none.
    [InlineData("for (const c = 0; c < 1; ) { c; break; }", new string[0])]
    public void The_temporaries_are_counted_within_their_program(string source, string[] expected)
    {
        using var context = new JSContext();
        Assert.Equal(expected, Temporaries(source));
        _ = Temporaries("for (let q = 0; q < 1; q++) { for (let r = 0; r < 1; r++) {} }");
        Assert.Equal(expected, Temporaries(source));

        static string[] Temporaries(string source)
            => TemporariesOf(new FastCompiler(new StringSpan(source), "x.js").Method);
    }

    /// <summary>The temporaries a compiled tree declares, each once, in the order of their names.</summary>
    internal static string[] TemporariesOf(BExpression<JSFunctionDelegate> compiled)
    {
        var printed = new StringWriter();
        compiled.Print(new System.CodeDom.Compiler.IndentedTextWriter(printed));
        return System.Text.RegularExpressions.Regex.Matches(printed.ToString(), @"JSVariable (\d+:\d+);")
            .Select(static m => m.Groups[1].Value)
            .Distinct()
            .Order(StringComparer.Ordinal)
            .ToArray();
    }

    /// <summary>
    /// Loops in direct eval code and in the code that calls it, whose <c>var</c> carriers a sloppy direct
    /// eval declares in one variable environment, keep their own values; the last row's function is
    /// compiled in eval code and called after that eval returned. These rows give the same results at
    /// <c>792ff56e</c>, where the parser named the carriers of both from 2: they check that the values
    /// survive the move of the rewrite, not that the names differ. The names are checked by
    /// <see cref="LexicalLoopDepthTests"/>.
    /// </summary>
    [Theory]
    [InlineData("(function () { var r = []; var n = 0; for (const x = 7; ;) { r.push(x); if (++n > 2) break; eval(\"for (const y of ['a']) {}\"); } return r.join(); })()", "7,7,7")]
    [InlineData("(function () { var s = ''; for (let i = 0; i < 2; i++) { eval(\"for (let j = 0; j < 2; j++) { s += i + '' + j + ','; }\"); } return s; })()", "00,01,10,11,")]
    [InlineData("(function () { var s = ''; for (const x of [1, 2]) { eval(\"for (const y of [3]) { s += x + '' + y; }\"); } return s; })()", "1323")]
    [InlineData("var f = eval(\"(function () { var r = [], n = 0; for (const x = 7; ;) { r.push(x); if (++n > 2) break; eval(\\\"for (const y of ['a']) {}\\\"); } return r.join(); })\"); f()", "7,7,7")]
    public void Loops_in_direct_eval_code_keep_their_values_beside_the_callers(string source, string expected)
    {
        using var context = new JSContext();
        Assert.Equal(expected, context.Eval(source).ToString());
    }

    /// <summary>
    /// A rewritten loop completes with the value ForBodyEvaluation gives it: V starts undefined, takes each
    /// iteration's body value that is not empty, and a <c>break</c> or <c>continue</c> completes by
    /// UpdateEmpty, so its own value wins when it has one and V when it has none. The statements a plan
    /// adds - the per-iteration declaration, the test it moves into the body, the guarded update, the copy
    /// back into the carriers and the <c>try</c> that runs the copy on a <c>continue</c> - take no part.
    /// Before they were marked, the test that ends the loop left it undefined, as an <c>if</c> without an
    /// <c>else</c> does, and an empty body of a <c>let</c> <c>for-of</c> or <c>for-in</c> loop gave the
    /// declaration's value. A <see langword="null"/> expected value is undefined. The values are those Node
    /// 22 gives, but for the last three rows: Node 22 has no <c>using</c>, and they are ForBodyEvaluation's,
    /// as a C-style <c>using</c> head is kept as written and adds nothing to the body. The first four rows are
    /// test262's <c>language/statements/for/cptn-decl-expr-iter.js</c> and <c>cptn-decl-expr-no-iter.js</c>
    /// with a <c>let</c> head for their <c>var</c> one, and the next four the C-style form of
    /// <c>for-of/cptn-decl-abrupt-empty.js</c>.
    /// </summary>
    [Theory]
    [InlineData("1; for (let run = true; run; run = false) { }", null)]
    [InlineData("2; for (let run = true; run; run = false) { 3; }", "3")]
    [InlineData("1; for (let run = false; run; ) { }", null)]
    [InlineData("2; for (let run = false; run; ) { 3; }", null)]
    [InlineData("1; for (let a; ; ) { break; }", null)]
    [InlineData("2; for (let b; ; ) { 3; break; }", "3")]
    [InlineData("4; outer: do { for (let a; ; ) { continue outer; } } while (false)", null)]
    [InlineData("5; outer: do { for (let b; ; ) { 6; continue outer; } } while (false)", "6")]
    [InlineData("for (let i = 0; i < 3; i++) { i; }", "2")]
    [InlineData("for (let i = 0; i < 3; i++) { (() => i)(); }", "2")]
    [InlineData("for (let i = 0; i < 3; i++) i;", "2")]
    [InlineData("for (let i = 0; i < 3;) { i++; }", "2")]
    [InlineData("for (let [a, b] = [0, 3]; a < b; a++) { a * 10; }", "20")]
    [InlineData("for (let i = 0; i < 3; i++) { let i = 'x' + 1; i; }", "x1")]
    [InlineData("for (let i = 0; i < 2; i++) for (let j = 0; j < 2; j++) i * 10 + j;", "11")]
    [InlineData("for (let i = 0; i < 3; i++, (() => i)) { i; }", "2")]
    [InlineData("for (let i = 0; i < 3; i++) { try { i; } finally { 'f'; } }", "2")]
    [InlineData("for (const c = 5, n = [0]; n[0] < 3; n[0]++) { c + n[0]; }", "7")]
    [InlineData("for (const k = 1; ; ) { k; break; }", "1")]
    [InlineData("1; for (let i = 0; i < 3; i++) { }", null)]
    [InlineData("1; for (let i = 0; i < 3; i++) { let x = i; }", null)]
    [InlineData("1; for (let i = 0; i < 3; i++, (() => i)) { }", null)]
    [InlineData("1; for (let i = 0; i < 3;) { i++; var z; }", "2")]
    [InlineData("1; for (const c = 0, n = [0]; n[0] < 3; n[0]++) { }", null)]
    [InlineData("for (let i = 0; i < 5; i++) { if (i < 2) continue; i; break; }", "2")]
    [InlineData("for (let i = 0; i < 3; i++) { if (i === 1) continue; i; }", "2")]
    [InlineData("for (let i = 0; i < 3; i++) { i; if (i === 2) continue; }", null)]
    [InlineData("for (let i = 0; i < 3; i++) { i; continue; }", "2")]
    [InlineData("1; for (let i = 0; i < 3; i++) { if (i === 2) continue; }", null)]
    [InlineData("for (let i = 0; i < 3; i++) { switch (i) { case 1: continue; } i; }", "2")]
    [InlineData("for (let i = 0; i < 3; i++) { i; if (i === 1) break; }", null)]
    [InlineData("for (let i = 0; ; i++) { if (i === 3) break; i; }", null)]
    [InlineData("for (let i = 0; i < 3; i++) { i; { break; } }", "0")]
    [InlineData("outer: for (let i = 0; i < 3; i++) { for (let j = 0; j < 3; j++) { i * 10 + j; if (j === 1) continue outer; } }", null)]
    [InlineData("outer: for (let i = 0; i < 3; i++) { for (;;) { i; continue outer; } }", "2")]
    [InlineData("(function () { return eval('for (let i = 0; i < 3; i++) { i; }'); })()", "2")]
    [InlineData("1; for (let [] = []; false; ) { }", null)]
    [InlineData("1; for (let x of [1, 2]) { }", null)]
    [InlineData("1; for (let x in { a: 1 }) { }", null)]
    [InlineData("1; for (const x of [1, 2]) { }", null)]
    [InlineData("for (let x of [1, 2]) { x; }", "2")]
    [InlineData("var n = 0; for (using u = null; n < 3; n++) { n; }", "2")]
    [InlineData("1; for (using u = null; ; ) { break; }", null)]
    [InlineData("2; for (using u = null; ; ) { 3; break; }", "3")]
    public void A_lexical_loop_completes_with_its_last_body_value(string source, string? expected)
    {
        using var context = new JSContext();
        var result = context.Eval(source, "x.js");
        if (expected == null)
            Assert.True(result.IsUndefined, source + " completed with " + result + ", not undefined");
        else
            Assert.Equal(expected, result.ToString());
    }
}

/// <summary>
/// The collection of the tests that replace <c>CoreScript.Compiler</c>, which is process-wide: it runs
/// alone, after the collections that run in parallel.
/// </summary>
[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class CompilerReplacementCollection
{
    public const string Name = "Replaces CoreScript.Compiler";
}

/// <summary>
/// The depth the temporaries of direct eval code are named by (decision D22), through the real path: the
/// constant the compiler emits for each direct eval, <c>DirectEvalSupport.Execute</c>, and the compile of the
/// eval code. A compiler that wraps the engine's records, for each program compiled, the depth the context
/// holds for it (<c>JSContext.DirectEvalCodeDepth</c>, internal, read by name) and the temporaries the
/// compiled tree declares.
/// </summary>
/// <remarks>
/// The wrapper compiles exactly as the engine's compiler does, and is in place for the length of one test, in
/// a collection that runs alone.
/// </remarks>
[Collection(CompilerReplacementCollection.Name)]
public sealed class LexicalLoopDepthTests
{
    private static readonly PropertyInfo DirectEvalCodeDepth = typeof(JSContext)
        .GetProperty("DirectEvalCodeDepth", BindingFlags.Instance | BindingFlags.NonPublic)!;

    private static readonly string[] Markers = ["/*S*/", "/*E1*/", "/*E2*/", "/*E3*/", "/*F1*/", "/*I1*/", "/*E4*/"];

    /// <summary>
    /// A script (S) calls a direct eval (E1) that returns a function; the function, called after E1 returned,
    /// calls a direct eval (E2). Direct eval code E3 calls the Function constructor (F1), and an indirect eval
    /// (I1) calls a direct eval (E4). Each program carries its own marker first, and the markers of the code it
    /// compiles later only inside string literals. E2 is two levels deep although only one direct eval runs
    /// when it is compiled: the depth is the compile-time depth of the code that calls <c>eval</c>, plus one.
    /// F1 and I1 are at 0, as no direct eval encloses them, and E4 one deeper than I1.
    /// </summary>
    [Fact]
    public void Direct_eval_code_is_one_level_deeper_than_the_code_that_calls_it_was_compiled()
    {
        const string script = """
            /*S*/ for (const s of [0]) {}
            var f = eval("/*E1*/ for (const a of [1]) {} (function () { return eval('/*E2*/ for (const b of [2]) {} 2'); })");
            var r = [f()];
            r.push(eval("/*E3*/ new Function('/*F1*/ for (const c of [3]) {} return 3')()"));
            r.push((0, eval)("/*I1*/ for (const d of [4]) {} eval('/*E4*/ for (const e of [5]) {} 5')"));
            r.join()
            """;

        var records = new List<(string Marker, int Depth, string[] Temporaries)>();
        var original = CoreScript.Compiler;
        CoreScript.Compiler = new RecordingCompiler(original, records);
        string result;
        try
        {
            using var context = new JSContext();
            result = context.Eval(script).ToString();
        }
        finally
        {
            CoreScript.Compiler = original;
        }

        Assert.Equal("2,3,5", result);

        (int Depth, string Temporary) Expected(string marker) => marker switch
        {
            "/*S*/" => (0, "0:1"),
            "/*E1*/" => (1, "1:1"),
            "/*E2*/" => (2, "2:1"),
            "/*E3*/" => (1, null),
            "/*F1*/" => (0, "0:1"),
            "/*I1*/" => (0, "0:1"),
            "/*E4*/" => (1, "1:1"),
            _ => throw new InvalidOperationException(marker),
        };

        Assert.Equal(Markers.Order(StringComparer.Ordinal), records.Select(static r => r.Marker).Distinct().Order(StringComparer.Ordinal));
        Assert.All(records, record =>
        {
            var (depth, temporary) = Expected(record.Marker);
            Assert.True(depth == record.Depth, record.Marker + " was compiled at depth " + record.Depth + ", not " + depth);
            Assert.Equal(temporary == null ? [] : new[] { temporary }, record.Temporaries);
        });
    }

    // Records each compile of a program that holds a marker: the program's own marker (the first in its text),
    // the depth the context holds as the compiler reads it, and the temporaries the compiled tree declares.
    private sealed class RecordingCompiler(IJSCompiler inner, List<(string Marker, int Depth, string[] Temporaries)> records) : IJSCompiler
    {
        public BExpression<JSFunctionDelegate> Compile(in StringSpan code, string location = null, IList<string> argsList = null, ICodeCache codeCache = null)
        {
            var depth = Depth();
            return Record(code.Value, depth, inner.Compile(code, location, argsList, codeCache));
        }

        public BExpression<JSFunctionDelegate> Compile(in StringSpan code, in JSCompilationOptions options, string location = null, IList<string> argsList = null, ICodeCache codeCache = null)
        {
            var depth = Depth();
            return Record(code.Value, depth, inner.Compile(code, options, location, argsList, codeCache));
        }

        private static int Depth() => JSEngine.Current is JSContext context ? (int)DirectEvalCodeDepth.GetValue(context)! : -1;

        private BExpression<JSFunctionDelegate> Record(string text, int depth, BExpression<JSFunctionDelegate> compiled)
        {
            var marker = Markers
                .Select(m => (Marker: m, Index: text.IndexOf(m, StringComparison.Ordinal)))
                .Where(static m => m.Index >= 0)
                .OrderBy(static m => m.Index)
                .Select(static m => m.Marker)
                .FirstOrDefault();
            if (marker == null)
                return compiled;

            var temporaries = LexicalLoopTests.TemporariesOf(compiled);
            lock (records)
                records.Add((marker, depth, temporaries));
            return compiled;
        }
    }
}
