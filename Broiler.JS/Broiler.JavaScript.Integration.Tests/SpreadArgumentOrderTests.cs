using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A spread in an argument list or an array literal is iterated where it stands (ECMA-262 13.3.8.1 and 13.2.4.1). An
/// argument list was iterated only after its last argument, in a generator or async body an array literal too where a later
/// element suspends.
/// </summary>
public class SpreadArgumentOrderTests
{
    // `L` logs its argument and returns it. `it` is an iterable of 7 and 8 that logs its start and each step, `bad` one
    // whose second step throws. `set` writes x when it is iterated. `f` shows its arguments.
    private const string Prelude = """
        var L = v => (log.push(typeof v === 'function' ? 'F' : typeof v === 'object' ? 'O' : v), v);
        var S = v => Array.isArray(v) ? '[' + v.map(S) + ']' : String(v);
        function f() { return [...arguments].map(S).join('|'); }
        function C() { this.name = f(...arguments); }
        function tag(strings, ...values) { return f(...values); }
        function make() { var s = f(...arguments); return strings => s + strings[0]; }
        var o = { m() { return (this === o) + '|' + f(...arguments); } };
        var it = () => ({ [Symbol.iterator]() { log.push('it'); var i = 7; return { next() { log.push('n'); return { value: i++, done: i > 9 }; } }; } });
        var bad = () => ({ [Symbol.iterator]() { log.push('bad'); var i = 0; return { next() { if (i++) throw new RangeError(); return { value: 0, done: false }; } }; } });
        var set = { *[Symbol.iterator]() { x = 5; } };
        function drive(g) { var r = g.next(); while (!r.done) { log.push('yield'); r = g.next(r.value); } return r.value; }
        var fail = e => { result = e.name; };
        """;

    private static JSContext CreateContext()
    {
        var context = new JSContext();
        context.Execute(Prelude);
        return context;
    }

    // One context serves all programs of a row; each starts with the variables they write set anew.
    private static void AssertRuns(JSContext context, string statement, string expected)
    {
        // Execute runs the jobs an async body leaves.
        context.Execute("var log = [], x = 1, undef = undefined, result = undefined; try { " + statement + " } catch (e) { fail(e); }");
        Assert.Equal((statement, expected), (statement, context.Eval("result + ' ' + log.join()").ToString()));
    }

    private static string[] Suspending(string expression) =>
    [
        $"result = drive((function* () {{ return {expression}; }})());",
        $"result = drive((function* () {{ for (;;) {{ try {{ return {expression}; }} finally {{ undef = 0; }} }} }})());",
        $"result = drive((function* () {{ with ({{}}) {{ return {expression}; }} }})());",
        $"result = drive(({{ *m() {{ let r = {expression}; return r; }} }}).m());"
    ];

    private static string[] Async(string expression) =>
    [
        $"(async function () {{ return {expression}; }})().then(v => {{ result = v; }}, fail);",
        $"(async () => {{ let r = {expression}; return r; }})().then(v => {{ result = v; }}, fail);",
        $"(async function* () {{ return {expression}; }})().next().then(r => {{ result = r.value; }}, fail);"
    ];

    [Theory]
    // Every form of call, and the literal.
    [InlineData("f(L(1), ...it(), L(2))", "1|7|8|2 1,it,n,n,n,2")]
    [InlineData("new C(...it(), L(2)).name", "7|8|2 it,n,n,n,2")]
    [InlineData("o.m(...it(), L(2))", "true|7|8|2 it,n,n,n,2")]
    [InlineData("L(o)[L('m')](...it(), L(2))", "true|7|8|2 O,m,it,n,n,n,2")]
    [InlineData("f?.(...it(), L(2))", "7|8|2 it,n,n,n,2")]
    [InlineData("o?.m(...it(), L(2))", "true|7|8|2 it,n,n,n,2")]
    [InlineData("o.m?.(...it(), L(2))", "true|7|8|2 it,n,n,n,2")]
    [InlineData("(o?.m)(...it(), L(2))", "true|7|8|2 it,n,n,n,2")]
    [InlineData("undef?.(...it(), L(2))", "undefined ")]
    [InlineData("eval(...it(), L(2))", "7 it,n,n,n,2")]
    [InlineData("make(...it(), L(2))`t`", "7|8|2t it,n,n,n,2")]
    [InlineData("tag`${[...it(), L(2)]}${L(3)}`", "[7,8,2]|3 it,n,n,n,2,3")]
    [InlineData("S([L(1), ...it(), L(2)])", "[1,7,8,2] 1,it,n,n,n,2")]
    // More than one spread, one in another's value, and a list past the four inline arguments.
    [InlineData("f(...it(), ...it())", "7|8|7|8 it,n,n,n,it,n,n,n")]
    [InlineData("f(...[L(1), ...it()], L(2))", "1|7|8|2 1,it,n,n,n,2")]
    [InlineData("f(...[], L(1), ...'ab', L(2), ...[], L(3))", "1|a|b|2|3 1,2,3")]
    [InlineData("f(...[])", " ")]
    // A later argument changes what was spread, and the iteration changes what a later argument reads.
    [InlineData("(a => f(...a, a.push(3), ...a))([1, 2])", "1|2|3|1|2|3 ")]
    [InlineData("f(x, ...set, x)", "1|5 ")]
    // Nothing after an error is evaluated. A callee that cannot be called is an error after the arguments.
    [InlineData("f(L(1), ...1, L(2))", "TypeError 1")]
    [InlineData("new C(...undef, L(2))", "TypeError ")]
    [InlineData("f(...bad(), L(2))", "RangeError bad")]
    [InlineData("undef(...it(), L(2))", "TypeError it,n,n,n,2")]
    [InlineData("new undef(...it(), L(2))", "TypeError it,n,n,n,2")]
    // The value is not asked for its length.
    [InlineData("f(...{ get length() { L('length'); }, [Symbol.iterator]: () => it()[Symbol.iterator]() })", "7|8 it,n,n,n")]
    public void A_Spread_Is_Iterated_Where_It_Stands(string expression, string expected)
    {
        using var context = CreateContext();
        string[] programs =
        [
            $"result = {expression};",
            $"result = (function () {{ return {expression}; }})();",
            $"result = (() => {expression})();",
            $"result = ({{ m() {{ return {expression}; }} }}).m();",
            $"result = (function () {{ with ({{}}) {{ return {expression}; }} }})();",
            .. Suspending(expression),
            .. Async(expression)
        ];
        foreach (var program in programs)
            AssertRuns(context, program, expected);
    }

    [Theory]
    // After the spread.
    [InlineData("f(...it(), yield L(2))", "7|8|2 it,n,n,n,2,yield")]
    [InlineData("new C(...it(), yield L(2)).name", "7|8|2 it,n,n,n,2,yield")]
    [InlineData("o.m(...it(), yield L(2))", "true|7|8|2 it,n,n,n,2,yield")]
    [InlineData("o?.m(...it(), yield L(2))", "true|7|8|2 it,n,n,n,2,yield")]
    [InlineData("(o?.m)(...it(), yield L(2))", "true|7|8|2 it,n,n,n,2,yield")]
    [InlineData("make(...it(), yield L(2))`t`", "7|8|2t it,n,n,n,2,yield")]
    [InlineData("S([...it(), yield L(2)])", "[7,8,2] it,n,n,n,2,yield")]
    [InlineData("S([, ...it(), yield L(2), ...it(), L(3)])", "[,7,8,2,7,8,3] it,n,n,n,2,yield,it,n,n,n,3")]
    [InlineData("tag`${[...it(), yield L(2)]}${L(3)}`", "[7,8,2]|3 it,n,n,n,2,yield,3")]
    // Before it and in it.
    [InlineData("f(yield L(1), ...it(), L(2))", "1|7|8|2 1,yield,it,n,n,n,2")]
    [InlineData("S([yield L(1), ...it(), L(2)])", "[1,7,8,2] 1,yield,it,n,n,n,2")]
    [InlineData("f(L(1), ...(yield it()), L(2))", "1|7|8|2 1,yield,it,n,n,n,2")]
    [InlineData("S([...it(), ...(yield it()), L(2)])", "[7,8,7,8,2] it,n,n,n,yield,it,n,n,n,2")]
    [InlineData("f(...[yield L(1), ...it(), yield L(2)], L(3))", "1|7|8|2|3 1,yield,it,n,n,n,2,yield,3")]
    // The error comes before the suspension, and a write after it does not reach a value taken before.
    [InlineData("f(...1, yield L(2))", "TypeError ")]
    [InlineData("S([...bad(), yield L(2)])", "RangeError bad")]
    [InlineData("S([x, ...set, x, yield (x = 9), x])", "[1,5,9,9] yield")]
    // The same for the other literals whose elements have an effect as they are added.
    [InlineData("JSON.stringify({ ...{ get a() { return L(1); } }, b: yield L(2) })", "{\"a\":1,\"b\":2} 1,2,yield")]
    [InlineData("`${{ toString: () => L('a') }}${yield L(2)}`", "a2 a,2,yield")]
    [InlineData("(v => v.a + v.b)({ get a() { return 1; }, set a(v) { }, b: yield L(2) })", "3 2,yield")]
    public void A_Suspension_Stands_Before_In_Or_After_A_Spread(string expression, string expected)
    {
        using var context = CreateContext();
        foreach (var program in Suspending(expression))
            AssertRuns(context, program, expected);

        // An await in the place of each yield; nothing logs its resumption.
        var awaitedExpected = expected.Replace(",yield", "", StringComparison.Ordinal).Replace(" yield", " ", StringComparison.Ordinal);
        foreach (var program in Async(expression.Replace("yield ", "await ", StringComparison.Ordinal)))
            AssertRuns(context, program, awaitedExpected);
    }

    [Theory]
    [InlineData("result = new (class extends C { constructor() { super(L(1), ...it(), L(2)); } })().name;", "1|7|8|2 1,it,n,n,n,2")]
    [InlineData("result = new (class extends C { constructor() { (() => super(...it(), L(2)))(); } })().name;", "7|8|2 it,n,n,n,2")]
    [InlineData("new (class extends C { constructor() { super(...1, L(2)); } })();", "TypeError ")]
    [InlineData("new (class extends C { constructor() { (async () => { super(...it(), await L(2)); return this.name; })().then(v => { result = v; }, fail); return {}; } })();", "7|8|2 it,n,n,n,2")]
    [InlineData("result = ({ __proto__: { m: f }, t() { return super.m(...it(), L(2)); } }).t();", "7|8|2 it,n,n,n,2")]
    [InlineData("result = drive(({ __proto__: { m: f }, *t() { return super.m(...it(), yield L(2)); } }).t());", "7|8|2 it,n,n,n,2,yield")]
    public void A_Super_Call_Iterates_A_Spread_Where_It_Stands(string statement, string expected)
    {
        using var context = CreateContext();
        AssertRuns(context, statement, expected);
    }
}
