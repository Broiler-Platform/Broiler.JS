using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The binding a sloppy direct eval's <c>var</c> is in a function (ECMA-262 19.2.1.3): one of the variable environment of the
/// function that runs the eval, in a context with the default options and in a script host's.
/// </summary>
public class EvalVarBindingTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            Assert.Equal(expected, context.Eval(source).ToString());
        }
    }

    [Theory]
    [InlineData("eval('var x=1'); return x", "1")]
    [InlineData("eval('var x'); return x", "4")]
    [InlineData("eval('var x=1'); x++; return x", "2")]
    [InlineData("eval('var x=1'); return arguments[0]", "1")]
    [InlineData("eval('var x=1'); return [delete x, x].join()", "false,1")]
    [InlineData("eval('var x=1; delete x'); return x", "1")]
    [InlineData("eval('var x=\"s\"'); return typeof x", "string")]
    [InlineData("var f = () => x; eval('var x=1'); return f()", "1")]
    [InlineData("var f = () => { x = 7; }; eval('var x=1'); f(); return x", "7")]
    [InlineData("eval('var f=()=>x; var x=1'); x = 8; return f()", "8")]
    [InlineData("with ({}) { eval('var x=1'); x++; } return x", "2")]
    [InlineData("with ({}) { eval('var x=1'); return [delete x, x].join(); }", "false,1")]
    public void A_Var_Named_Like_A_Parameter_Is_The_Parameter(string body, string expected)
    {
        Check(expected, $"(function (x) {{ {body}; }})(4)");
        Check(expected, $"(function () {{ var x = 100; return (function (x) {{ {body}; }})(4); }})()");
    }

    [Theory]
    // With parameter expressions the body has a variable environment apart from the parameters' (10.2.11, step 28).
    [InlineData("eval('var x=2'); return [x, q()].join()", "2,1")]
    [InlineData("eval('var x'); return [x, q()].join()", ",1")]
    [InlineData("eval('var x=2'); x++; return [x, q()].join()", "3,1")]
    [InlineData("eval('var x=2'); return typeof x + typeof q()", "numbernumber")]
    [InlineData("eval('var x=2'); return [delete x, x, q()].join()", "true,1,1")]
    [InlineData("eval('var x=2; delete x'); return [x, q()].join()", "1,1")]
    [InlineData("eval('function x(){ return 8; }'); return [x(), q()].join()", "8,1")]
    [InlineData("eval('{ function x(){ return 8; } }'); return [x(), q()].join()", "8,1")]
    [InlineData("var f = () => x++; f(); eval('var x=5'); f(); return [x, q()].join()", "6,2")]
    [InlineData("eval('x=9'); return [x, q()].join()", "9,9")]
    [InlineData("eval('var x=2'); return [eval('x'), eval('()=>x')(), eval('q()')].join()", "2,2,1")]
    [InlineData("eval('var x=2'); with ({}) { x++; return [x, q()].join(); }", "3,1")]
    [InlineData("eval('var x=2'); with ({}) { return [delete x, x, q()].join(); }", "true,1,1")]
    // The body has a variable of the name already.
    [InlineData("var x; eval('var x=2'); return [x, q()].join()", "2,1")]
    [InlineData("var x = 5; eval('var x'); return [x, q()].join()", "5,1")]
    public void A_Var_Named_Like_A_Parameter_Beside_A_Parameter_Expression_Is_The_Bodys(string body, string expected)
    {
        foreach (var head in new[] { "function (x, q = () => x) {", "(x, q = () => x) => {", "function ([x], q = () => x) {", "function (x, q = () => eval('x')) {", "function (x, q = () => eval('()=>x')()) {" })
        {
            var argument = head.Contains("[x]") ? "[1]" : "1";
            Check(expected, $"({head} {body}; }})({argument})");
            Check(expected, $"(function () {{ var x = 100; return ({head} {body}; }})({argument}); }})()");
        }
    }

    [Theory]
    [InlineData("(function (q = eval('var y=1'), r = () => y) { eval('var y=2'); return [y, r()].join(); })()", "2,1")]
    [InlineData("(function (q = eval('var y=1'), r = () => y) { eval('var y'); return [y, r()].join(); })()", ",1")]
    [InlineData("(function (q = eval('var y=1'), r = () => y) { y = 3; eval('var y=2'); y = 4; return [y, r()].join(); })()", "4,3")]
    [InlineData("(function (q = eval('var y=1')) { eval('var y=2'); return [delete y, y, delete y, typeof y].join(); })()", "true,1,true,undefined")]
    [InlineData("(function (r = () => typeof y) { eval('var y=2'); return [y, r()].join(); })()", "2,undefined")]
    [InlineData("(function (r = () => eval('typeof y')) { eval('var y=2'); return [y, r()].join(); })()", "2,undefined")]
    [InlineData("(function () { var y = 0; return (function (r = () => y) { eval('var y=2'); return [y, r()].join(); })(); })()", "2,0")]
    [InlineData("(function () { var y = 0; return (function () { eval(''); return (function (r = () => y) { eval('var y=2'); return [y, r()].join(); })(); })(); })()", "2,0")]
    // An arrow's expression body, a generator's, a constructor's, and what outlives the call.
    [InlineData("((x, q = () => x) => (eval('var x=2'), [x, q()].join()))(1)", "2,1")]
    [InlineData("(function () { var g = (function* (x, q = () => x) { eval('var x=2'); yield; x++; yield [x, q()].join(); })(1); g.next(); return g.next().value; })()", "3,1")]
    [InlineData("new (class { constructor(x, q = () => x) { this.v = [eval('var x=2;x'), x, q()].join(); } })(1).v", "2,1,1")]
    [InlineData("(function () { var f = (function (x, q = () => x) { eval('var x=2'); return [() => x, q, () => { x++; }]; })(1); f[2](); return [f[0](), f[1]()].join(); })()", "3,1")]
    [InlineData("(function () { var f = (function (x, q = () => x) { with ({}) { eval('var x=2'); return [() => x, q, () => { x++; }]; } })(1); f[2](); return [f[0](), f[1]()].join(); })()", "3,1")]
    public void The_Parameter_List_Does_Not_See_What_An_Eval_In_The_Body_Declares(string source, string expected)
        => Check(expected, source);

    [Theory]
    // `var x=1` is the enclosing function's, by an eval there; the inner function's eval makes another.
    [InlineData("eval('var x=5'); return x", "5,1")]
    [InlineData("eval('var x'); return x", ",1")]
    [InlineData("eval('var x=5'); x++; return x", "6,1")]
    [InlineData("eval('var x=\"s\"'); return typeof x", "string,1")]
    [InlineData("eval('var x=5'); return delete x", "true,1")]
    [InlineData("eval('var x=5'); delete x; return x", "1,1")]
    [InlineData("eval('var x=5; delete x'); x = 2; return x", "2,2")]
    [InlineData("x = 3; eval('var x=5'); return x", "5,3")]
    [InlineData("var f = () => x; eval('var x=5'); return f()", "5,1")]
    [InlineData("eval('var x=5'); return (() => { x = 6; return x; })()", "6,1")]
    [InlineData("(function () { eval('var x=5'); })(); return x", "1,1")]
    [InlineData("(function () { eval('var x=5'); })(); eval('var x=6'); return x", "6,1")]
    [InlineData("eval('function x(){}'); return typeof x", "function,1")]
    public void A_Var_Of_An_Inner_Functions_Eval_Leaves_An_Outer_Evals(string body, string expected)
    {
        Check(expected, $"(function () {{ eval('var x=1'); var r = (function () {{ {body}; }})(); return [r, x].join(); }})()");
        Check(expected, $"(function () {{ eval('var x=1'); var r = (() => {{ {body}; }})(); return [r, x].join(); }})()");
        Check(expected, $"(function () {{ eval('var x=1'); eval('1'); return (function () {{ var r = (function () {{ {body}; }})(); return [r, x].join(); }})(); }})()");
    }

    [Fact]
    public void Each_Call_Of_A_Recursive_Function_Has_Its_Own()
        => Check("3210", "(function r(n) { eval('var x=n'); var s = n ? r(n - 1) : ''; return x + s; })(3)");

    [Theory]
    // The function that ran the eval has returned; `typeof x` at the end is outside it.
    [InlineData("() => x", "g()", "5,undefined")]
    [InlineData("() => typeof x", "g()", "number,undefined")]
    [InlineData("() => { x++; return x; }", "g() + g()", "13,undefined")]
    [InlineData("() => { x = 6; return x; }", "g()", "6,undefined")]
    [InlineData("() => { x += 'a'; x ??= 1; return x; }", "g()", "5a,undefined")]
    [InlineData("() => { [x] = [7]; for (x of [8]); return x; }", "g()", "8,undefined")]
    [InlineData("() => [delete x, typeof x]", "g()", "true,undefined,undefined")]
    [InlineData("[() => x, () => { x++; }]", "(g[1](), g[1](), g[0]())", "7,undefined")]
    [InlineData("() => () => () => x", "g()()()", "5,undefined")]
    [InlineData("function () { 'use strict'; return x; }", "g()", "5,undefined")]
    [InlineData("(p = x, q = () => x) => p + q()", "g()", "10,undefined")]
    [InlineData("class { m() { return x; } get a() { return x; } f = x; static s = x; }", "[new g().m(), new g().a, new g().f, g.s]", "5,5,5,5,undefined")]
    [InlineData("function (x) { return x; }", "g(2)", "2,undefined")]
    [InlineData("() => { eval('var x=6'); return () => x; }", "g()()", "6,undefined")]
    [InlineData("() => { eval('var y=6'); return () => x + y; }", "g()()", "11,undefined")]
    [InlineData("() => eval('x')", "g()", "5,undefined")]
    [InlineData("() => eval('()=>x')()", "g()", "5,undefined")]
    [InlineData("() => eval('()=>()=>x')", "g()()()", "5,undefined")]
    [InlineData("() => { with ({}) { return x; } }", "g()", "5,undefined")]
    [InlineData("() => { with ({ x: 1 }) { return x; } }", "g()", "1,undefined")]
    [InlineData("new Function('return typeof x')", "g()", "undefined,undefined")]
    public void A_Closure_Keeps_The_Variable_After_The_Function_Returns(string closure, string use, string expected)
    {
        foreach (var body in new[] { $"eval('var x=5'); return {closure};", $"var h = {closure.Replace("static s = x", "static get s() { return x; }")}; eval('var x=5'); return h;" })
        {
            foreach (var head in new[] { "function () {", "() => {", "function (p = 1) {" })
            {
                Check(expected, $"(function () {{ var g = ({head} {body} }})(); return [{use}, typeof x].join(); }})()");
                Check(expected, $"var g = ({head} {body} }})(); [{use}, typeof x].join()");
            }
        }
    }

    [Theory]
    [InlineData("(function () { var f = n => { eval('var x=' + n); return () => x++; }, a = f(1), b = f(5); return [a(), b(), a(), b()].join(); })()", "1,5,2,6")]
    [InlineData("(function () { eval('var x=1'); var i = (function () { eval('var x=5'); return () => x; })(); return [i(), x].join(); })()", "5,1")]
    [InlineData("(function () { var x = 1, g = (function () { eval('var x=5'); return [() => delete x, () => x]; })(); return [g[1](), g[0](), g[1](), g[0](), x].join(); })()", "5,true,1,false,1")]
    [InlineData("(function () { function* k() { eval('var x=5'); yield; x++; yield () => x; } var i = k(); i.next(); return i.next().value(); })()", "6")]
    [InlineData("(function () { var g = (function () { eval('var x=5'); return cb => cb(); })(); return g(() => typeof x); })()", "undefined")]
    [InlineData("(function () { var g = (function () { eval('var x=5'); return () => (function (x) { return eval('()=>x'); })(1); })(); return g()(); })()", "1")]
    public void A_Closure_Has_The_Variable_Of_Its_Own_Scope(string source, string expected)
        => Check(expected, source);

    [Theory]
    // A class runs its constructor's code, and its field initializers with it.
    [InlineData("class { constructor() { this.f = x; } }")]
    [InlineData("class { f = x; }")]
    [InlineData("class { f = x; constructor() {} }")]
    [InlineData("class { f = eval('x'); }")]
    [InlineData("class { f = new.target === undefined ? x : 0; }")]
    [InlineData("class { f = (() => x)(); }")]
    [InlineData("class extends Object { f = x; }")]
    [InlineData("class extends Object { f = x; constructor() { super(); } }")]
    [InlineData("class extends (class { f = x; }) {}")]
    public void A_Class_Constructor_Keeps_The_Variable(string declaration)
    {
        const string Uses = "[new C().f, new (class extends C {})().f, new (class extends C { constructor() { super(); } })().f, new C() instanceof C, typeof x].join()";
        Check("5,5,5,true,undefined", $"(function () {{ var C = (function () {{ eval('var x=5'); return {declaration}; }})(); return {Uses}; }})()");
        Check("5,5,5,true,undefined", $"(function () {{ var C = (function () {{ var D = {declaration}; eval('var x=5'); return D; }})(); return {Uses}; }})()");
    }

    [Theory]
    // A generator, an async function and an async generator close over the variable as any other function does, at every step.
    [InlineData("function* () { yield x; }", "out(g().next().value)", "5")]
    [InlineData("function* () { yield; x++; yield; yield x; }", "var i = g(); i.next(); i.next(); out(i.next().value)", "6")]
    [InlineData("{ *m() { yield typeof x; } }", "out(g.m().next().value)", "number")]
    [InlineData("function* (p = x) { yield () => p + x; }", "out(g().next().value())", "10")]
    [InlineData("function* () { yield eval('x'); }", "out(g().next().value)", "5")]
    [InlineData("function* () { yield [delete x, typeof x].join(); }", "out(g().next().value)", "true,undefined")]
    [InlineData("async function () { return x; }", "g().then(out)", "5")]
    [InlineData("async function () { await 0; x++; await 0; return x; }", "g().then(out)", "6")]
    [InlineData("async () => { await 0; return x; }", "g().then(out)", "5")]
    [InlineData("{ async m() { await 0; return () => x; } }", "g.m().then(f => out(f()))", "5")]
    [InlineData("async function* () { yield x; }", "g().next().then(r => out(r.value))", "5")]
    [InlineData("async function* () { yield; await 0; yield x; }", "var i = g(); i.next(); i.next().then(r => out(r.value))", "5")]
    [InlineData("{ async *m() { for await (var v of [0]) yield x + v; } }", "g.m().next().then(r => out(r.value))", "5")]
    public void A_Generator_Or_Async_Function_Keeps_The_Variable_After_The_Function_Returns(string function, string use, string expected)
    {
        foreach (var body in new[] { $"eval('var x=5'); return ({function});", $"var h = ({function}); eval('var x=5'); return h;" })
        {
            foreach (var head in new[] { "function () {", "() => {", "function (p = 1) {" })
            {
                foreach (var scriptHost in new[] { false, true })
                {
                    using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
                    context.Eval("var result; function out(value) { result = value; }");
                    context.Eval($"(function () {{ var g = ({head} {body} }})(); {use}; }})()");
                    Assert.Equal(expected, context.Eval("String(result)").ToString());
                    Assert.Equal("undefined", context.Eval("typeof x").ToString());
                }
            }
        }
    }

    [Theory]
    // The variable a closure keeps is no property of the global object, and indirect eval code does not see it.
    [InlineData("(function () { eval('var x=5'); return () => globalThis.x; })()()", "undefined")]
    [InlineData("(function () { eval('var x=5'); return () => [typeof globalThis.x, x].join(); })()()", "undefined,5")]
    [InlineData("(function () { eval('var x=5'); return () => { globalThis.x = 7; return [globalThis.x, x].join(); }; })()()", "7,5")]
    [InlineData("(function () { eval('var x=5'); return () => (0, eval)('typeof x'); })()()", "undefined")]
    [InlineData("(function () { eval('var x=5'); return function* () { yield typeof globalThis.x; }; })()().next().value", "undefined")]
    public void The_Variable_A_Closure_Keeps_Is_Not_The_Global_Objects(string source, string expected)
        => Check(expected, source);
}
