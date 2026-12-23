using System.Linq;
using Broiler.JavaScript.Ast.Expressions;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Parser;

namespace Broiler.JavaScript.Compiler.Tests;

// FreeNameScan, the facade over the semantic model's free names (milestone SJL-15.5, commit 10e): which names a function references
// but does not itself bind. Every fixture is a pair or a negative: a scanner that returned every identifier would pass a test that
// only checks a free name is present, so these check that the bound ones are ABSENT.
public sealed class FreeNameScanTests
{
    private static (string[] Free, bool Dynamic) Scan(string source)
    {
        var program = new FastParser(new FastTokenStream(new StringSpan(source))).ParseProgram();
        var function = FindFirstFunction(program) ?? throw new System.InvalidOperationException("no function in source");
        var scan = FreeNameScan.Of(function);
        return (scan.Free.OrderBy(n => n, System.StringComparer.Ordinal).ToArray(), scan.Dynamic);
    }

    private static AstFunctionExpression FindFirstFunction(Broiler.JavaScript.Ast.AstNode node)
    {
        var finder = new Finder();
        finder.Visit(node);
        return finder.Found;
    }

    private sealed class Finder : Broiler.JavaScript.Ast.AstReduce
    {
        public AstFunctionExpression Found;

        protected override Broiler.JavaScript.Ast.AstNode VisitFunctionExpression(AstFunctionExpression function)
        {
            Found ??= function;
            return function;
        }

        protected override Broiler.JavaScript.Ast.VariableDeclarator VisitVariableDeclarator(
            Broiler.JavaScript.Ast.VariableDeclarator declarator)
        {
            Visit(declarator.Identifier);
            if (declarator.Init != null)
                Visit(declarator.Init);
            return declarator;
        }
    }

    /// <summary>Every function's free set from the one-pass form, keyed by source order.</summary>
    private static string[][] ScanAll(string source)
    {
        var program = new FastParser(new FastTokenStream(new StringSpan(source))).ParseProgram();
        var all = FreeNameScan.ForProgram(program);
        var ordered = new System.Collections.Generic.List<string[]>();
        var finder = new AllFinder(all, ordered);
        finder.Visit(program);
        return [.. ordered];
    }

    private sealed class AllFinder(
        System.Collections.Generic.Dictionary<AstFunctionExpression, FreeNameScan> all,
        System.Collections.Generic.List<string[]> ordered) : Broiler.JavaScript.Ast.AstReduce
    {
        protected override Broiler.JavaScript.Ast.AstNode VisitFunctionExpression(AstFunctionExpression function)
        {
            if (all.TryGetValue(function, out var scan))
                ordered.Add([.. scan.Free.OrderBy(n => n, System.StringComparer.Ordinal)]);

            return base.VisitFunctionExpression(function);
        }

        protected override Broiler.JavaScript.Ast.VariableDeclarator VisitVariableDeclarator(
            Broiler.JavaScript.Ast.VariableDeclarator declarator)
        {
            Visit(declarator.Identifier);
            if (declarator.Init != null)
                Visit(declarator.Init);
            return declarator;
        }
    }

    [Fact]
    public void TheOnePassFormGivesEachNestedFunctionItsOwnSet()
    {
        // The per-function form cannot answer this at all — it reports one set for whatever it was
        // handed — and the deferral needs one per site, because each deferred body boxes its own
        // captures.
        var sets = ScanAll("var f = function (a) { return function (b) { return a + b + c; }; };");

        Assert.Equal(2, sets.Length);
        Assert.Equal(["c"], sets[0]);        // outer: `a` is its own parameter, `c` is free
        Assert.Equal(["a", "c"], sets[1]);   // inner: `b` is its own, `a` and `c` come from above
    }

    [Fact]
    public void AParameterBindsAndAnUndeclaredNameDoesNot()
    {
        // The pair the whole walk exists for, and the one a mention-collector cannot answer.
        Assert.Empty(Scan("var f = function (x) { return x; };").Free);
        Assert.Equal(["x"], Scan("var f = function () { return x; };").Free);
    }

    [Fact]
    public void AVarIsFunctionScopedAndALetIsBlockScoped()
    {
        // `{ var x; } x` is bound and `{ let x; } x` is free — the difference the scope stack
        // exists to model, and the one case where "collect the declarations" without scoping gives
        // the wrong answer in the UNSAFE direction.
        Assert.Empty(Scan("var f = function () { { var x = 1; } return x; };").Free);
        Assert.Equal(["x"], Scan("var f = function () { { let x = 1; } return x; };").Free);
    }

    [Fact]
    public void AHoistedDeclarationBindsAReferenceThatPrecedesIt()
    {
        // `f(); function f(){}` and `x; var x;` are both bound: hoisting is why the walk needs a
        // pass before the walk. Without it these read free, and the deferral would box a name the
        // body declares itself.
        Assert.Empty(Scan("var o = function () { f(); function f() {} };").Free);
        Assert.Empty(Scan("var o = function () { return x; var x = 1; };").Free);
    }

    [Fact]
    public void ANamedFunctionExpressionBindsItsOwnName()
    {
        Assert.Empty(Scan("var f = function g () { return g; };").Free);
    }

    [Fact]
    public void ArgumentsIsBoundByAFunctionAndNotByAnArrow()
    {
        Assert.Empty(Scan("var f = function () { return arguments; };").Free);
        Assert.Equal(["arguments"], Scan("var f = () => arguments;").Free);
    }

    [Fact]
    public void CaptureIsTransitiveThroughANestedFunction()
    {
        // A body two levels down reaching a name two levels up is the shape `RelayRewriteTests`
        // exists for, and the deferral has to box it at the top.
        Assert.Equal(["outer"], Scan("var f = function () { return function () { return outer; }; };").Free);

        // ...and the inner function's own binding stops it.
        Assert.Empty(Scan("var f = function () { return function (outer) { return outer; }; };").Free);
    }

    [Fact]
    public void ACatchParameterBindsOnlyInsideItsHandler()
    {
        Assert.Empty(Scan("var f = function () { try { } catch (e) { return e; } };").Free);
        Assert.Equal(["e"], Scan("var f = function () { try { } catch (q) { } return e; };").Free);
    }

    [Fact]
    public void DestructuringBindsItsTargetsAndReadsItsDefaults()
    {
        // The two sides of one declarator go opposite ways, which is the easiest thing here to get
        // backwards: `{ a: b } = o` binds b and reads o.
        Assert.Equal(["fallback"], Scan("var f = function ({ a, b = fallback }) { return a + b; };").Free);
        Assert.Equal(["src"], Scan("var f = function () { var { p: q } = src; return q; };").Free);
        Assert.Equal(["src"], Scan("var f = function () { var [m, n] = src; return m + n; };").Free);
    }

    [Fact]
    public void APropertyNameIsNotAReference()
    {
        // `{ a: 1 }` does not read `a`, and `o.a` does not either — but `o[a]` does. A scanner that
        // counted property names would box a binding for every object literal key in the program.
        Assert.Empty(Scan("var f = function (o) { return { a: 1, b: o.c }; };").Free);
        Assert.Equal(["k"], Scan("var f = function (o) { return o[k]; };").Free);
    }

    [Fact]
    public void ADirectEvalOrWithMakesTheBodyUndeferrable()
    {
        // Neither can be described by a free-name set — they reach bindings that are never
        // mentioned — so the answer is not a bigger set, it is "do not defer this one".
        Assert.True(Scan("var f = function () { eval('x = 1'); };").Dynamic);
        Assert.True(Scan("var f = function (o) { with (o) { y; } };").Dynamic);
        Assert.False(Scan("var f = function (o) { return o.x; };").Dynamic);
    }

    [Fact]
    public void ALoopVariableAndItsBodyResolveTogether()
    {
        Assert.Equal(["limit"], Scan("var f = function () { for (var i = 0; i < limit; i++) { } return i; };").Free);
        Assert.Equal(["items"], Scan("var f = function () { for (const it of items) { it; } };").Free);
    }

    [Fact]
    public void ThisIsNoName()
    {
        // The walk this type once was reported `this` as a name of every function that uses it.
        Assert.Equal(["x"], Scan("var f = () => { this; return x; };").Free);
    }

    [Fact]
    public void AFunctionIsFoundWhateverGoalItsSourceWasParsedWith()
    {
        var program = new FastParser(new FastTokenStream(new StringSpan("import m from 'm'; var f = function () { return m; }; await f();"), null, FastParserOptions.Module)).ParseProgram();
        Assert.Equal(["m"], FreeNameScan.Of(FindFirstFunction(program)).FreeInOrder);
    }

    [Fact]
    public void AFunctionWhoseSourceIsNotFoundIsDynamic()
    {
        // A part of a source, which is no program from its start: nothing is claimed about the names.
        var span = new StringSpan("}}} var f = function () { return x; };", 4, 34);
        var program = new FastParser(new FastTokenStream(span)).ParseProgram();
        var scan = FreeNameScan.Of(FindFirstFunction(program));
        Assert.True(scan.Dynamic);
        Assert.Empty(scan.Free);
    }
}
