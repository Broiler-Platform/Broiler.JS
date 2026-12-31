using System.Diagnostics;
using Broiler.JavaScript.BuiltIns.Array.Typed;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Storage;
using Xunit;

namespace Broiler.JavaScript.Modules.Tests;

/// <summary>
/// Agents, each a thread with a realm of its own, that share the memory of a SharedArrayBuffer as the script host's
/// <c>$262.agent</c> does; and the timers a script's run waits for.
/// </summary>
public class SharedMemoryTests
{
    private sealed class AgentContext(bool waitBlocks = true) : JSModuleContext(
        new SynchronizationContext(), JavaScriptFeatureFlags.AllExperimentalEs2026,
        new JSContextOptions { ScriptHostMode = true, AtomicsWaitBlocks = waitBlocks });

    private const string Head = "var log = []; var add = v => { log.push(v); }; var a = new Int32Array(sab);"
        + "var waitFor = (i, v) => { while (Atomics.load(a, i) !== v); };";

    // Runs each script in an agent, with the same memory behind its `sab`, and gives what each logged.
    private static string[] RunAgents(int bytes, params string[] scripts)
    {
        var memory = new SharedMemory(new byte[bytes], new WaiterList());
        memory.Waiters.CrossAgents();
        var agents = scripts.Select(script => Task.Factory.StartNew(() =>
        {
            using var context = new AgentContext();
            context[KeyStrings.GetOrCreate("sab")] = new SharedArrayBuffer(memory);
            context.RunClassicScript(Head + script, "agent.js", ".");
            return context.Eval("log.join()").ToString();
        }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default)).ToArray();
        Assert.True(Task.WaitAll(agents, TimeSpan.FromSeconds(60)), "an agent did not end");
        return [.. agents.Select(agent => agent.Result)];
    }

    [Fact]
    public void ABufferOverSharedMemoryIsOneOfItsRealm()
        => Assert.Equal(["true,true,8", "true,true,8"], RunAgents(8,
            "add(sab instanceof SharedArrayBuffer); add(Object.getPrototypeOf(sab) === SharedArrayBuffer.prototype); add(sab.byteLength);",
            "add(sab instanceof SharedArrayBuffer); add(Object.getPrototypeOf(sab) === SharedArrayBuffer.prototype); add(sab.byteLength);"));

    // Each agent changes neighbouring elements, so an update of more than the element's bytes shows too.
    [Theory]
    [InlineData("Int8Array", "1", "")]
    [InlineData("Uint8Array", "1", "")]
    [InlineData("Int16Array", "1", "")]
    [InlineData("Uint16Array", "1", "")]
    [InlineData("Int32Array", "1", "")]
    [InlineData("Uint32Array", "1", "")]
    [InlineData("BigInt64Array", "1n", "n")]
    [InlineData("BigUint64Array", "1n", "n")]
    public void NoUpdateIsLost(string type, string one, string suffix)
    {
        const int count = 5000;
        var update = $"const v = new {type}(sab, 32); a[0] = 0; Atomics.add(a, 1, 1); waitFor(1, 2);"
            + $"for (let i = 0; i < {count}; i++) {{ Atomics.add(v, 0, {one}); Atomics.sub(v, 1, {one}); Atomics.xor(v, 2, {one});"
            + $" let old; do {{ old = Atomics.load(v, 3); }} while (Atomics.compareExchange(v, 3, old, old + {one}) !== old); }}"
            + "Atomics.add(a, 2, 1); waitFor(2, 2);"
            + $"const w = new {type}([{2 * count}{suffix}, -{2 * count}{suffix}, 0{suffix}, {2 * count}{suffix}]);"
            + "add([0, 1, 2, 3].every(i => v[i] === w[i]));";
        Assert.Equal(["true", "true"], RunAgents(64, update, update));
    }

    [Fact]
    public void WaitBlocksUntilAnotherAgentNotifies()
        => Assert.Equal(["ok", "1"], RunAgents(16,
            "add(Atomics.wait(a, 0, 0));",
            "let n; while ((n = Atomics.notify(a, 0)) === 0); add(n);"));

    // Whichever comes first, the store or the wait, the wait does not miss it.
    [Fact]
    public void AWaitDoesNotMissAChangeOfTheElement()
        => Assert.Equal(["2000", "2000"], RunAgents(16,
            "let n = 0; for (let i = 0; i < 2000; i++) { while (Atomics.load(a, 0) === i) Atomics.wait(a, 0, i); n++; Atomics.store(a, 1, i + 1); Atomics.notify(a, 1); } add(n);",
            "let n = 0; for (let i = 0; i < 2000; i++) { Atomics.store(a, 0, i + 1); Atomics.notify(a, 0); while (Atomics.load(a, 1) === i) Atomics.wait(a, 1, i); n++; } add(n);"));

    [Theory]
    [InlineData("Atomics.wait(a, 0, 0, 50)", "timed-out")]
    [InlineData("Atomics.wait(a, 0, 0, -1)", "timed-out")]
    [InlineData("Atomics.wait(a, 0, 1)", "not-equal")]
    [InlineData("new ShadowRealm().evaluate('Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0, 50)')", "timed-out")]
    public void AWaitEnds(string wait, string expected)
    {
        var elapsed = Stopwatch.StartNew();
        Assert.Equal([expected], RunAgents(16, $"add({wait});"));
        Assert.True(!wait.Contains("50") || elapsed.ElapsedMilliseconds >= 50, "the wait ended before its timeout");
    }

    // Without a timeout too, the promise settles in the agent that waits, whose run waits for it.
    [Theory]
    [InlineData("")]
    [InlineData(", 60000")]
    public void NotifySettlesAPromiseOfAnotherAgent(string timeout)
        => Assert.Equal(["first ok,second ok", "2"], RunAgents(16,
            $"Atomics.waitAsync(a, 0, 0{timeout}).value.then(v => add('first ' + v)); Atomics.waitAsync(a, 0, 0{timeout}).value.then(v => add('second ' + v)); Atomics.store(a, 1, 1);",
            "waitFor(1, 1); add(Atomics.notify(a, 0));"));

    [Fact]
    public void ARunDoesNotWaitForAPromiseNothingCanSettle()
    {
        using var context = new AgentContext();
        context.RunClassicScript("Atomics.waitAsync(new Int32Array(new SharedArrayBuffer(4)), 0, 0);", "script.js", ".");
    }

    // The options of an embedder leave its one agent unblocked.
    [Fact]
    public void WaitDoesNotBlockByDefault()
    {
        using var context = new AgentContext(waitBlocks: false);
        Assert.Equal("timed-out", context.Eval("Atomics.wait(new Int32Array(new SharedArrayBuffer(4)), 0, 0)").ToString());
    }

    [Fact]
    public void AGrowableBufferIsNotShared()
    {
        using var context = new AgentContext();
        var buffer = (SharedArrayBuffer)context.Eval("new SharedArrayBuffer(4, { maxByteLength: 8 })");
        Assert.Throws<JSException>(() => buffer.ShareMemory());
    }

    [Theory]
    [InlineData("setTimeout(() => add('timer'), 20); add('script');", "script,timer")]
    [InlineData("setTimeout(() => setTimeout(() => Promise.resolve('job').then(add), 10), 10);", "job")]
    [InlineData("setTimeout(add, 10, 'argument');", "argument")]
    [InlineData("clearTimeout(setTimeout(() => add('timer'), 60000)); add('script');", "script")]
    [InlineData("const t = setTimeout(() => add('timer'), 5); const end = Date.now() + 100; while (Date.now() < end); clearTimeout(t); add('script');", "script")]
    public void ARunWaitsForItsTimers(string script, string expected)
    {
        var elapsed = Stopwatch.StartNew();
        Assert.Equal([expected], RunAgents(16, script));
        Assert.True(elapsed.ElapsedMilliseconds < 50_000, "the run waited for a timer that was cleared");
    }

    [Fact]
    public void ATimerOfARunThatThrewIsDropped()
    {
        using var context = new AgentContext();
        Assert.Throws<JSException>(() => context.RunClassicScript("setTimeout(() => {}, 20); throw 1;", "script.js", "."));
        Thread.Sleep(100);
        Assert.Equal("1", context.Eval("1").ToString());
    }
}
