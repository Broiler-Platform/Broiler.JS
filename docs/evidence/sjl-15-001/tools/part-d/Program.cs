// The 11 sources of FreeNameScanTests.TheOnePassFormAgreesWithAnIndependentOracle, a test commit 10e deleted with the walk it held
// against a second one, and the free names that second one, the definition, gives each of their functions in source order. The
// names are written by hand from the definition: what a function's own code references and what its nested functions leave
// free, less what it binds. Exit 0 where FreeNameScan gives them, 1 where it does not.
using System;
using System.Linq;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Compiler;
using Broiler.JavaScript.Parser;

(string Source, string[] Names)[] sources =
[
    ("var f = function (x) { return x; };", [""]),
    ("var f = function () { return x; };", ["x"]),
    ("var f = function () { { var x = 1; } return x; };", [""]),
    ("var f = function () { return function () { return outer; }; };", ["outer", "outer"]),
    ("var f = function () { return function (outer) { return outer; }; };", ["", ""]),
    ("var f = function (a) { return function () { return function () { return a + b; }; }; };", ["b", "a b", "a b"]),
    ("var f = function () { try { } catch (q) { } return e; };", ["e"]),
    ("var f = function ({ a, b = fallback }) { return a + b; };", ["fallback"]),
    ("var f = function (o) { return { a: 1, b: o.c }; };", [""]),
    ("var o = function () { f(); function f() { return z; } };", ["z", "z"]),
    ("var f = function (a) { return function (b) { return function (c) { return a + b + c + d; }; }; };", ["d", "a d", "a b d"]),
];

var failed = 0;
foreach (var (source, names) in sources)
{
    var program = new FastParser(new FastTokenStream(new StringSpan(source))).ParseProgram();
    var found = FreeNameScan.ForProgram(program).OrderBy(pair => pair.Key.Start.Span.Offset).Select(pair => string.Join(' ', pair.Value.Free.Order(StringComparer.Ordinal))).ToArray();
    var same = found.SequenceEqual(names);
    failed += same ? 0 : 1;
    Console.WriteLine($"{(same ? "same" : "DIFFERS")}\t{source}\texpected [{string.Join("] [", names)}]\tfound [{string.Join("] [", found)}]");
}

Console.WriteLine($"{sources.Length} sources, {failed} differ");
return failed == 0 && sources.Length == 11 ? 0 : 1;
