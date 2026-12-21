using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// An array destructuring assignment whose value an enclosing expression uses (ECMA-262 13.15.2 and 13.15.5). The pattern
/// closes its iterator in a try statement, which the CLR enters only with an empty evaluation stack: where operands stood
/// before it, the function was an invalid program. In a generator or async body the pattern ran before those operands.
/// </summary>
public class ArrayPatternValueTests
{
    // `L` logs its argument and returns it. `it` is an iterable of 0, 1, 2 that logs each step and its closing; `undef`
    // holds undefined, so that a default runs. `f` shows its arguments: a source that is no array by its name.
    private const string Prelude = """
        var log = [], x = undefined, y = undefined, o = { k: 0, n: 1, m() { return (this === o) + '|' + f(...arguments); } };
        var L = v => (log.push(typeof v === 'function' ? 'F' : v), v);
        var S = v => Array.isArray(v) ? '[' + v.map(S) + ']' : v !== null && typeof v === 'object' ? (v.name || '{' + Object.keys(v).map(k => k + ':' + S(v[k])) + '}') : String(v);
        function f() { return [...arguments].map(S).join('|'); }
        function C() { this.name = f(...arguments); }
        function tag(strings, ...values) { return f(...values); }
        function it(name = 'it') {
            var i = 0;
            return { name, [Symbol.iterator]() {
                return { next() { log.push('next'); return { value: i++, done: i > 3 }; }, return() { log.push('close'); return {}; } };
            } };
        }
        var undef = { name: 'undef', [Symbol.iterator]() {
            return { next() { log.push('next'); return { value: undefined, done: false }; }, return() { log.push('close'); return {}; } };
        } };
        function drive(g) { var r = g.next(); while (!r.done) { log.push('resume'); r = g.next(r.value); } return r.value; }
        """;

    // One context serves a row; the prelude sets every variable anew.
    private static string Run(JSContext context, string statement)
    {
        // Execute runs the jobs an async body leaves.
        context.Execute(Prelude + "\nvar result = undefined;\nvar fail = e => { result = e.name; };\n" + statement);
        return context.Eval("result + ' ' + log.join()").ToString();
    }

    private static void AssertEverywhere(string expression, string expected)
    {
        using var context = new JSContext();
        string[] programs =
        [
            $"result = (function () {{ return {expression}; }})();",
            $"result = (() => {expression})();",
            $"result = ({{ m() {{ return {expression}; }} }}).m();",
            $"result = (function () {{ with ({{}}) {{ return {expression}; }} }})();",
            $"result = (function () {{ var x, y; return {expression}; }})();",
            $"result = (function () {{ let x, y; return (() => {expression})(); }})();",
            $"result = (function (a, b = {expression}) {{ return b; }})();",
            $"result = ((a, b = {expression}) => b)();",
            $"result = ({{ m(a, b = {expression}) {{ return b; }} }}).m();",
            $"result = (function* (a, b = {expression}) {{ return b; }})().next().value;",
            $"result = (function* () {{ return {expression}; }})().next().value;",
            $"result = (function* () {{ var x, y; with ({{}}) {{ return {expression}; }} }})().next().value;",
            $"(async function () {{ return {expression}; }})().then(v => {{ result = v; }}, fail);",
            $"(async (a, b = {expression}) => b)().then(v => {{ result = v; }}, fail);",
            $"result = eval({System.Text.Json.JsonSerializer.Serialize(expression)});"
        ];

        foreach (var program in programs)
            Assert.Equal((program, expected), (program, Run(context, $"try {{ {program} }} catch (e) {{ fail(e); }}")));
    }

    [Theory]
    // The expressions of the report.
    [InlineData("String([x] = [5])", "5 ")]
    [InlineData("([x] = [5]).length", "1 ")]
    [InlineData("[[x] = [5], 7].length", "2 ")]
    // An argument of a call, of new and of a method; a receiver and a computed callee.
    [InlineData("f(L(1), [x] = it(), L(2))", "1|it|2 1,next,close,2")]
    [InlineData("new C(L(1), [x] = it(), L(2)).name", "1|it|2 1,next,close,2")]
    [InlineData("o.m(L(1), [x] = it(), L(2))", "true|1|it|2 1,next,close,2")]
    [InlineData("o?.m(L(1), [x] = it())", "true|1|it 1,next,close")]
    [InlineData("f(1, 2, 3, 4, [x] = it(), L(6))", "1|2|3|4|it|6 next,close,6")]
    [InlineData("f(L(1), ...[[x] = it()], 2)", "1|it|2 1,next,close")]
    [InlineData("([x] = [5]).concat(L(1)).join()", "5,1 1")]
    [InlineData("([x] = [5])[L('concat')](L(1)).join()", "5,1 concat,1")]
    // An element or a property of a literal, and the right side of an assignment.
    [InlineData("S([L(1), [x] = it(), L(2)])", "[1,it,2] 1,next,close,2")]
    [InlineData("S({ a: L(1), b: [x] = it(), [L('c')]: L(2) })", "{a:1,b:it,c:2} 1,next,close,c,2")]
    [InlineData("S({ [L('a')]: [x] = it(), b: L(1) })", "{a:it,b:1} a,next,close,1")]
    [InlineData("S(o.p = [x] = it()) + S(o.p)", "itit next,close")]
    [InlineData("S(L(o)[L('p')] = [x] = it()) + S(o.p)", "itit [object Object],p,next,close")]
    [InlineData("S(y = [x] = it())", "it next,close")]
    // An operand, and a substitution of a template.
    [InlineData("L(1) + ([x] = [5])", "15 1")]
    [InlineData("([x] = [5]) + L(1)", "51 1")]
    [InlineData("L(9) - ([x] = [5])", "4 9")]
    [InlineData("L(9) < ([x] = [5])", "false 9")]
    [InlineData("L(0) || S([x] = it())", "it 0,next,close")]
    [InlineData("L('0') in ([x] = [5])", "true 0")]
    [InlineData("o.n += ([x] = [5])", "15 ")]
    [InlineData("f(L(1) ? ([x] = it()) : 0, L(2))", "it|2 1,next,close,2")]
    [InlineData("`${L(1)}-${[x] = [5]}-${L(2)}`", "1-5-2 1,2")]
    [InlineData("tag`${L(1)}-${[x] = it()}-${L(2)}`", "1|it|2 1,next,close,2")]
    // Nested patterns, patterns in and around object patterns, and one pattern inside another's value.
    [InlineData("f(L(1), [[x], y] = [it(), 2])", "1|[it,2] 1,next,close")]
    [InlineData("f(L(1), { p: [x] } = { p: it() })", "1|{p:it} 1,next,close")]
    [InlineData("f(L(1), [{ x }, ...y] = [{ x: 4 }, 5])", "1|[{x:4},5] 1")]
    [InlineData("f(L(1), [x = L(2)] = undef, L(3))", "1|undef|3 1,next,2,close,3")]
    [InlineData("f(L(1), [x] = [[y] = it()], L(2))", "1|[it]|2 1,next,close,2")]
    [InlineData("f(x, [x] = [5], x)", "undefined|[5]|5 ")]
    [InlineData("f(L(1), String([x] = [String([y] = [5])]), L(2))", "1|5|2 1,2")]
    public void The_Value_Of_An_Array_Pattern_May_Be_Used_Anywhere(string expression, string expected)
        => AssertEverywhere(expression, expected);

    [Theory]
    // An iterator that throws is not closed. One whose element's evaluation throws is closed, and an error of the closing
    // itself is then dropped; else it is the result.
    [InlineData("f(L(1), [x] = { [Symbol.iterator]: () => ({ next() { throw new RangeError }, return() { L('close'); } }) }, L(2))", "RangeError 1")]
    [InlineData("f(L(1), [x = null.p] = undef, L(2))", "TypeError 1,next,close")]
    [InlineData("f(L(1), [x = null.p] = { [Symbol.iterator]: () => ({ next: () => ({}), return() { L('close'); throw new RangeError } }) }, L(2))", "TypeError 1,close")]
    [InlineData("f(L(1), [x] = { [Symbol.iterator]: () => ({ next: () => ({}), return() { L('close'); throw new RangeError } }) }, L(2))", "RangeError 1,close")]
    [InlineData("f(L(1), [[x = null.p]] = [undef], L(2))", "TypeError 1,next,close")]
    [InlineData("f(L(1), [x] = 1, L(2))", "TypeError 1")]
    public void An_Error_In_The_Pattern_Leaves_The_Enclosing_Expression(string expression, string expected)
        => AssertEverywhere(expression, expected);

    [Theory]
    // In the pattern.
    [InlineData("f(L(1), [x = (yield L(2))] = undef, L(3))", "1|undef|3 1,next,2,resume,close,3")]
    [InlineData("f(L(1), [x] = [(yield L(2))], L(3))", "1|[2]|3 1,2,resume,3")]
    [InlineData("f(L(1), [[x = (yield L(2))], y] = [undef, 4], L(3))", "1|[undef,4]|3 1,next,2,resume,close,3")]
    [InlineData("f(L(1), { p: [x = (yield L(2))] } = { p: undef }, L(3))", "1|{p:undef}|3 1,next,2,resume,close,3")]
    [InlineData("new C(L(1), [x = (yield L(2))] = undef, L(3)).name", "1|undef|3 1,next,2,resume,close,3")]
    [InlineData("o.m(L(1), [x = (yield L(2))] = undef, L(3))", "true|1|undef|3 1,next,2,resume,close,3")]
    [InlineData("S([L(1), [x = (yield L(2))] = undef, L(3)])", "[1,undef,3] 1,next,2,resume,close,3")]
    [InlineData("S({ a: L(1), [L('b')]: [x = (yield L(2))] = undef, c: L(3) })", "{a:1,b:undef,c:3} 1,b,next,2,resume,close,3")]
    [InlineData("S(L(o)[L('p')] = [x = (yield L(2))] = undef)", "undef [object Object],p,next,2,resume,close")]
    [InlineData("L(9) - ([x] = [(yield L(2))])", "7 9,2,resume")]
    [InlineData("`${L(1)}${[x] = [(yield L(2))]}${L(3)}`", "123 1,2,resume,3")]
    // Beside it.
    [InlineData("f((yield L(1)), [x] = it(), (yield L(2)))", "1|it|2 1,resume,next,close,2,resume")]
    [InlineData("f(x, [x] = [5], (yield x), x)", "undefined|[5]|5|5 resume")]
    [InlineData("S([(yield L(1)), [x] = it(), (yield L(2))])", "[1,it,2] 1,resume,next,close,2,resume")]
    [InlineData("(yield L(9)) - ([x] = [5]) - (yield L(1))", "3 9,resume,1,resume")]
    [InlineData("f([x] = [L(1)], [x = (yield L(2))] = undef, [y] = [L(3)])", "[1]|undef|[3] 1,next,2,resume,close,3")]
    // With no pattern: what stands before a suspension runs before it.
    [InlineData("L(9) - (yield L(2))", "7 9,2,resume")]
    [InlineData("L(9) < (yield L(2))", "false 9,2,resume")]
    [InlineData("L([7])[(yield L(0))]", "7 7,0,resume")]
    [InlineData("L(f)(yield L(2))", "2 F,2,resume")]
    [InlineData("L(o)[L('p')] = (yield L(2))", "2 [object Object],p,2,resume")]
    [InlineData("(x = 1) + (yield (x = 4)) + x", "9 resume")]
    public void A_Suspension_May_Stand_In_The_Pattern_Or_Beside_It(string expression, string expected)
    {
        using var context = new JSContext();
        string[] generators =
        [
            $"result = drive((function* () {{ return {expression}; }})());",
            $"result = drive((function* () {{ var x, y; return {expression}; }})());",
            $"result = drive((function* () {{ with ({{}}) {{ return {expression}; }} }})());",
            $"result = drive((function* () {{ try {{ return {expression}; }} finally {{ y = 0; }} }})());",
            $"result = drive((function* () {{ for (;;) {{ var r = {expression}; break; }} return r; }})());"
        ];
        foreach (var program in generators)
            Assert.Equal((program, expected), (program, Run(context, program)));

        // An await in the place of each yield; nothing logs its resumption.
        var awaited = expression.Replace("yield ", "await ", StringComparison.Ordinal);
        var awaitedExpected = expected.Replace(",resume", "", StringComparison.Ordinal).Replace(" resume", " ", StringComparison.Ordinal);
        string[] asyncs =
        [
            $"(async function () {{ return {awaited}; }})().then(v => {{ result = v; }}, fail);",
            $"(async () => {{ let x, y; return {awaited}; }})().then(v => {{ result = v; }}, fail);",
            $"(async function* () {{ return {awaited}; }})().next().then(r => {{ result = r.value; }}, fail);"
        ];
        foreach (var program in asyncs)
            Assert.Equal((program, awaitedExpected), (program, Run(context, program)));
    }

    [Theory]
    // Where the statement around the expression jumps, or tests it.
    [InlineData("for (var i = 0; i < 3; i++) { var r = f(L(i), [x] = it()); if (i === 1) break; } return r;", "1|it 0,next,close,1,next,close")]
    [InlineData("switch (5) { case [y] = [5]: return 1; case ([y] = [5], 5): return f(L(2), [x] = it()); }", "2|it 2,next,close")]
    [InlineData("try { return f(L(1), [x] = it()); } finally { L(3); }", "1|it 1,next,close,3")]
    [InlineData("a: for (;;) { for (;;) { f(L(1), [x] = it()); break a; } } return x;", "0 1,next,close")]
    [InlineData("return new (class extends C { constructor() { super(L(1), [x] = it()); } })().name;", "1|it 1,next,close")]
    [InlineData("return new (class { a = L(1); b = f(L(2), [x] = it()); })().b;", "2|it 1,2,next,close")]
    public void A_Statement_May_Hold_The_Enclosing_Expression(string statements, string expected)
    {
        using var context = new JSContext();
        foreach (var program in new[] { $"result = (function () {{ {statements} }})();", $"result = drive((function* () {{ {statements} }})());", $"(async () => {{ {statements} }})().then(v => {{ result = v; }}, fail);" })
            Assert.Equal((program, expected), (program, Run(context, program)));
    }
}
