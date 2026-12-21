using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// Generators and async functions that direct eval code creates are closures over the function that ran the eval (ECMA-262
/// 19.2.1.1, 27.5.3): they read and write its variables at every step, also after it has returned. In a context with the
/// default options and in a script host's.
/// </summary>
public class EvalGeneratorCaptureTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            context.Eval("var result; function out(value) { result = value; }");
            var value = context.Eval(source);
            var result = context.Eval("result");
            Assert.Equal(expected, (result.IsUndefined ? value : result).ToString());
        }
    }

    [Theory]
    [InlineData("(function () { var b = 5; return eval('(function* () { yield b; })'); })()().next().value", "5")]
    [InlineData("(function (b) { return eval('(function* (a = b) { yield a + b; })'); })(4)().next().value", "8")]
    [InlineData("(function () { let b = 5; const c = 6; return eval('(function* () { yield b + c; })'); })()().next().value", "11")]
    [InlineData("(function () { 'use strict'; var b = 5; return eval('(function* () { yield b; })'); })()().next().value", "5")]
    [InlineData("(function () { var b = 5; eval('function* g() { yield b; }'); return g; })()().next().value", "5")]
    [InlineData("(function () { var b = 5; return eval('({ *m() { yield b; } })'); })().m().next().value", "5")]
    [InlineData("(function () { var b = 5; return eval('(class { static *m() { yield b; } })'); })().m().next().value", "5")]
    [InlineData("(function () { var b = 5; return new (eval('(class { *#p() { yield b; } q() { return this.#p().next().value; } })')); })().q()", "5")]
    [InlineData("(function () { var a = 1; return (function () { var b = 2; return eval('(function* () { yield a + b; })'); })(); })()().next().value", "3")]
    [InlineData("(function () { var b = 5; return eval('eval(\"(function* () { yield b; })\")'); })()().next().value", "5")]
    [InlineData("[...(function () { var b = 5; return eval('({ [Symbol.iterator]: function* () { yield b; yield b + 1; } })'); })()].join()", "5,6")]
    [InlineData("[1, 2].map((function () { var b = 5; return eval('(function* (x) { yield b + x; })'); })()).map(g => g.next().value).join()", "6,7")]
    public void A_Generator_Function_Eval_Code_Creates_Reads_The_Callers_Variables(string source, string expected)
        => Check(expected, source);

    [Theory]
    [InlineData("(function () { var b = 1, r = []; for (var v of eval('(function* () { b++; yield b; b += 10; yield b; b = 7; yield typeof b; })')()) r.push(v, b); return r.join(); })()", "2,2,12,12,number,7")]
    [InlineData("(function () { var b = 1, g = eval('(function* () { yield b; yield b; })')(), r = g.next().value; b = 2; return r + ',' + g.next().value; })()", "1,2")]
    [InlineData("(function () { var b = 1; return [eval('(function* () { yield b++; yield b++; yield b; })'), () => b]; })().reduce((f, read) => [...f(), read()].join())", "1,2,3,3")]
    [InlineData("(function () { var b = 5; return eval('var c = b + 1; (function* () { yield c; c++; yield c + b; })'); })()().next().value", "6")]
    [InlineData("[...(function () { var b = 5; return eval('let c = b + 1; (function* () { yield c; c++; yield c + b; })'); })()()].join()", "6,12")]
    // Two activations of one caller, and a resumer with a variable of the name.
    [InlineData("(function () { function mk(b) { return eval('(function* () { yield b; b++; yield b; })'); } var x = mk(1)(), y = mk(10)(), b = 99; return [x.next().value, y.next().value, x.next().value, y.next().value, b].join(); })()", "1,10,2,11,99")]
    // The caller's variables are not the resumer's.
    [InlineData("(function () { var g = (function () { var secret = 5; return eval('(function* () { yield secret; yield secret; })'); })()(); g.next(); return [typeof secret, eval('typeof secret'), g.next().value].join(); })()", "undefined,undefined,5")]
    [InlineData("[...(function () { var i = (function () { var c = 1; return eval('(function* () { yield c; yield c + 1; })'); })(); var c = 3; return eval('(function* () { yield c; yield* i(); yield c; })'); })()()].join()", "3,1,2,3")]
    // throw() and return().
    [InlineData("(function () { var b = 5, g = eval('(function* () { try { yield; } catch (e) { yield b + e; } })')(); g.next(); return g; })().throw(1).value", "6")]
    [InlineData("(function () { var b = 5, g = eval('(function* () { try { yield; } finally { b = 9; } })')(); g.next(); return [g, () => b]; })().reduce((g, read) => (g.return(1), read()))", "9")]
    // What a later step creates: closures, generators, evals.
    [InlineData("(function () { var b = 5, g = eval('(function* () { yield; yield () => b; })')(); g.next(); return g; })().next().value()", "5")]
    [InlineData("(function () { var b = 5, g = eval('(function* () { yield; yield function* () { yield; yield b; }; })')(); g.next(); return g; })().next().value().return(4).value", "4")]
    [InlineData("[...(function () { var b = 5, g = eval('(function* () { yield; yield function* () { yield; yield b; }; })')(); g.next(); return g; })().next().value()].join()", ",5")]
    [InlineData("[...(function () { var b = 5; return eval('(function* () { eval(\"var k = b\"); yield k; k++; yield k; yield eval(\"k + b\"); })'); })()()].join()", "5,6,11")]
    [InlineData("[...(function () { var b = 5; return eval('(function* () { with ({ x: 1 }) { yield b + x; b++; yield b + x; x = 8; yield b + x; } yield b + typeof x; })'); })()()].join()", "6,7,14,6undefined")]
    // A caller that is a suspended generator itself.
    [InlineData("(function () { var i = (function* () { var b = 5; yield; yield eval('(function* () { yield b; b++; yield b; })'); b = 20; yield b; })(); i.next(); var g = i.next().value(); return [g.next().value, g.next().value, i.next().value].join(); })()", "5,6,20")]
    public void A_Generator_Reads_And_Writes_The_Callers_Variables_At_Every_Step(string source, string expected)
        => Check(expected, source);

    [Theory]
    [InlineData("(function () { var b = 5; return eval('(async function () { return b; })'); })()().then(out)", "5")]
    [InlineData("(function () { var b = 5; return eval('(async () => b)'); })()().then(out)", "5")]
    [InlineData("(function (b) { return eval('(async function (a = b) { await 0; return a + b; })'); })(4)().then(out)", "8")]
    [InlineData("(function () { var b = 5; eval('async function g() { await 0; return b; }'); return g; })()().then(out)", "5")]
    [InlineData("(function () { var b = 5; return eval('({ async m() { await 0; return b; } })'); })().m().then(out)", "5")]
    [InlineData("(function () { var b = 5; return new (eval('(class { async m() { await 0; return b; } })')); })().m().then(out)", "5")]
    [InlineData("(function () { 'use strict'; var b = 5; return eval('(async function () { b = 6; await 0; return b; })'); })()().then(out)", "6")]
    [InlineData("(function () { var b = 1; return [eval('(async function () { b++; await 0; b++; await 0; b++; return b; })'), () => b]; })().reduce((f, read) => f().then(v => out(v + ',' + read())))", "4,4")]
    [InlineData("(function () { function mk(b) { return eval('(async function () { b++; await 0; b++; return b; })'); } Promise.all([mk(1)(), mk(10)()]).then(v => out(v.join())); })()", "3,12")]
    [InlineData("(function () { var b = 5; return eval('(async function () { try { await Promise.reject(1); } catch (e) { return b + e; } })'); })()().then(out)", "6")]
    [InlineData("(function () { var b = 5; return eval('(async function () { await 0; return async () => { await 0; return ++b; }; })'); })()().then(f => f()).then(out)", "6")]
    [InlineData("(function () { var b = 5; return eval('(async function () { for await (var x of [b, b + 1]) b += x; return b; })'); })()().then(out)", "16")]
    [InlineData("(async function () { var b = 5; await 0; return eval('(async () => { await 0; return ++b; })'); })().then(f => f()).then(out)", "6")]
    public void An_Async_Function_Eval_Code_Creates_Reads_And_Writes_The_Callers_Variables(string source, string expected)
        => Check(expected, source);

    [Theory]
    [InlineData("(function () { var b = 5; return eval('(async function* () { yield b; })'); })()().next().then(v => out(v.value))", "5")]
    [InlineData("(function (b) { return eval('(async function* (a = b) { yield a + b; })'); })(4)().next().then(v => out(v.value))", "8")]
    [InlineData("(function () { var b = 5; return eval('({ async *m() { yield b; } })'); })().m().next().then(v => out(v.value))", "5")]
    [InlineData("(function () { var b = 5; return new (eval('(class { async *m() { await 0; yield b; } })')); })().m().next().then(v => out(v.value))", "5")]
    [InlineData("(function () { var b = 1; return [eval('(async function* () { b++; yield b; await 0; b++; yield b; })'), () => b]; })().reduce((f, read) => { var i = f(); i.next(); i.next().then(v => out(v.value + ',' + read())); })", "3,3")]
    public void An_Async_Generator_Eval_Code_Creates_Reads_And_Writes_The_Callers_Variables(string source, string expected)
        => Check(expected, source);
}
