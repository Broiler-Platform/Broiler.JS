using System.Diagnostics;
using System.Threading;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;
using Xunit;

namespace Broiler.JavaScript.Modules.Tests;

/// <summary>
/// Promise resolving functions and reaction handlers, <c>Atomics.waitAsync</c>'s waiters, and typed array operations whose
/// argument detaches the buffer, in a script whose run ends when its jobs have run.
/// </summary>
public class PromiseAndWaiterTests
{
    private sealed class ScriptContext() : JSModuleContext(
        new SynchronizationContext(), JavaScriptFeatureFlags.AllExperimentalEs2026, new JSContextOptions { ScriptHostMode = true });

    private static string Run(string script)
    {
        using var context = new ScriptContext();
        context.RunClassicScript("var log = []; var add = v => { log.push(v); };" + script, "script.js", ".");
        return context.Eval("log.join()").ToString();
    }

    // A thenable that has not settled yet has resolved the promise all the same.
    [Theory]
    [InlineData("new Promise(r => { r({ then(f) { f(1); } }); throw 2; }).then(add, e => add('rejected ' + e));", "1")]
    [InlineData("new Promise((r, j) => { r({ then(f) { f(1); } }); j(2); r(3); }).then(add, e => add('rejected ' + e));", "1")]
    [InlineData("Promise.resolve({ then(f) { f({ then(g) { g(1); } }); throw 2; } }).then(add, e => add('rejected ' + e));", "1")]
    [InlineData("Promise.resolve({ then(f, j) { j(1); f(2); throw 3; } }).then(add, e => add('rejected ' + e));", "rejected 1")]
    [InlineData("Promise.resolve({ then() { throw 3; } }).then(add, e => add('rejected ' + e));", "rejected 3")]
    public void OnlyTheFirstCallOfAResolvingFunctionCounts(string script, string expected) => Assert.Equal(expected, Run(script));

    [Theory]
    [InlineData("Promise.resolve(1).then(function () { add(this === globalThis); });", "true")]
    [InlineData("Promise.reject(1).catch(function () { 'use strict'; add(this === undefined); });", "true")]
    [InlineData("Promise.resolve(1).then(new Proxy(add, {}));", "1")]
    [InlineData("Promise.resolve(1).then(class {}).catch(e => add(e.name));", "TypeError")]
    [InlineData("Promise.resolve(1).then(() => add(2)).then(add);", "2,")]
    public void AReactionHandlerIsCalled(string script, string expected) => Assert.Equal(expected, Run(script));

    [Theory]
    [InlineData("all([1, 2])", "[1,2]")]
    [InlineData("all([])", "[]")]
    [InlineData("allSettled([1, Promise.reject(2)])", "[{\"status\":\"fulfilled\",\"value\":1},{\"status\":\"rejected\",\"reason\":2}]")]
    [InlineData("any([Promise.reject(1), Promise.reject(2)]).catch(e => e.errors)", "[1,2]")]
    [InlineData("allSettledKeyed({ a: 1 })", "{\"a\":{\"status\":\"fulfilled\",\"value\":1}}")]
    public void CombinatorsCallNoSetterOfAPrototype(string call, string expected)
        => Assert.Equal(expected, Run(
            "const spots = [[Array.prototype, 0], [Array.prototype, 1], [Object.prototype, 'status'], [Object.prototype, 'value'], [Object.prototype, 'reason']];"
            + $"const inputs = Promise.{call}; let called = false;"
            + "for (const [o, k] of spots) Object.defineProperty(o, k, { __proto__: null, set() { called = true; }, configurable: true });"
            + "inputs.then(v => { for (const [o, k] of spots) delete o[k]; log = [called ? 'called' : JSON.stringify(v)]; });"));

    private const string View = "const a = new Int32Array(new SharedArrayBuffer(16)); const wait = (i, t) => Atomics.waitAsync(a, i, 0, t).value.then(add);";

    [Theory]
    [InlineData("wait(0); add(Atomics.notify(a, 0));", "1,ok")]
    [InlineData("wait(0); wait(0); wait(0); add(Atomics.notify(a, 0, 2));", "2,ok,ok")]
    [InlineData("wait(0); add(Atomics.notify(a, 1)); add(Atomics.notify(a, 0, 0));", "0,0")]
    [InlineData("wait(1); add(Atomics.notify(new Int32Array(a.buffer, 4), 0));", "1,ok")]
    [InlineData("wait(0, 60000); add(Atomics.notify(a, 0)); add(Atomics.notify(a, 0));", "1,0,ok")]
    [InlineData("wait(0, 30).then(() => add(Atomics.notify(a, 0)));", "timed-out,0")]
    [InlineData("wait(0, 60000); wait(0, 20).then(() => add(Atomics.notify(a, 0)));", "timed-out,1,ok")]
    [InlineData("add(Atomics.waitAsync(a, 0, 1).value); add(Atomics.waitAsync(a, 0, 0, 0).value);", "not-equal,timed-out")]
    public void NotifyWakesWhatWaitAsyncAdded(string script, string expected)
    {
        var elapsed = Stopwatch.StartNew();
        Assert.Equal(expected, Run(View + script));
        Assert.True(elapsed.ElapsedMilliseconds < 50_000, "the run waited for a timeout that notify had ended");
    }

    [Theory]
    [InlineData("add(t.lastIndexOf(undefined, detach(0)));", "-1")]
    [InlineData("add(t.lastIndexOf(0, 5));", "1")]
    [InlineData("Atomics.load(t, detach(0));", "TypeError")]
    [InlineData("t.set([1], detach(0));", "TypeError")]
    [InlineData("t.set([1], detach(9));", "TypeError")]
    [InlineData("t.set([1], detach(-1));", "RangeError")]
    [InlineData("detach(0).valueOf(); t.set([1], { valueOf() { throw new EvalError(); } });", "EvalError")]
    [InlineData("t.set(new BigInt64Array(1), 9);", "TypeError")]
    [InlineData("t.set([7], 1); add(t);", "0,7")]
    public void AnArgumentThatDetachesTheBuffer(string script, string expected)
        => Assert.Equal(expected, Run("const t = new Int32Array(2); const detach = v => ({ valueOf() { t.buffer.transfer(); return v; } });"
            + "try {" + script + "} catch (e) { add(e.name); }"));

    // A shrunk, length-tracking view has no element past its new end.
    [Fact]
    public void LastIndexOfFindsNoUndefinedPastTheEnd()
        => Assert.Equal("-1,0", Run("const b = new ArrayBuffer(4, { maxByteLength: 4 }); const t = new Uint8Array(b);"
            + "const shrink = { valueOf() { b.resize(1); return 3; } }; add(t.lastIndexOf(undefined, shrink)); add(t.lastIndexOf(0, 3));"));

    [Theory]
    [InlineData("AsyncDisposableStack.prototype.disposeAsync.call({}).catch(e => add(e.name));", "TypeError")]
    [InlineData("AsyncDisposableStack.prototype[Symbol.asyncDispose].call(1).catch(e => add(e.name));", "TypeError")]
    [InlineData("dispose({ return() { return Promise.reject(1); } });", "rejected 1")]
    [InlineData("dispose({ return() { return Promise.resolve(1); } });", "undefined")]
    [InlineData("dispose({ return() { return 1; } });", "undefined")]
    [InlineData("dispose({ return: 1 });", "rejected TypeError")]
    [InlineData("dispose({});", "undefined")]
    public void AsyncDisposalSettlesItsPromise(string script, string expected)
        => Assert.Equal(expected, Run("const proto = Object.getPrototypeOf(Object.getPrototypeOf((async function* () {}).prototype));"
            + "const dispose = o => proto[Symbol.asyncDispose].call(o).then(v => add(String(v)), e => add('rejected ' + (e.name ?? e)));" + script));
}
