using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.BuiltIns.Array.Typed;

/// <summary>
/// The Shared Data Block of a <see cref="SharedArrayBuffer"/> of fixed length, without a realm: what a host carries from one
/// agent to another. <see cref="SharedArrayBuffer.ShareMemory"/> gives it, and
/// <see cref="SharedArrayBuffer(SharedMemory)"/> makes an object over the same bytes in the realm that is current. Internal:
/// only the test262 host shares memory between agents, until the gate of MOD-M7B (docs/roadmap/Concurrency.md) passes.
/// </summary>
internal sealed class SharedMemory
{
    internal SharedMemory(byte[] bytes, WaiterList waiters)
    {
        Bytes = bytes;
        Waiters = waiters;
    }

    internal byte[] Bytes { get; }

    internal WaiterList Waiters { get; }
}

/// <summary>
/// The waiters of one Shared Data Block, for all its byte indices, in the order they were added. Its lock is the critical
/// section of the specification's WaiterList: the element is compared and the waiter added under it, so a notify comes before
/// both or after both. No JavaScript runs under it.
/// </summary>
internal sealed class WaiterList
{
    private readonly List<Waiter> waiters = [];
    private readonly Lock criticalSection = new();
    private bool crossesAgents;

    /// <summary>Adds the waiter <paramref name="create"/> makes if the element still has the value waited for.</summary>
    public Waiter AddIf(Func<bool> hasExpectedValue, Func<Waiter> create)
    {
        lock (criticalSection)
        {
            if (!hasExpectedValue())
                return null;

            var waiter = create();
            waiters.Add(waiter);
            waiter.OtherAgentMayWake = crossesAgents;
            return waiter;
        }
    }

    /// <summary>Whether the waiter was still waiting, which it no longer is.</summary>
    public bool Remove(Waiter waiter)
    {
        lock (criticalSection)
            return waiters.Remove(waiter);
    }

    public List<Waiter> RemoveFirst(long byteIndex, double count)
    {
        var removed = new List<Waiter>();
        lock (criticalSection)
        {
            for (var i = 0; i < waiters.Count && removed.Count < count;)
            {
                if (waiters[i].ByteIndex != byteIndex)
                {
                    i++;
                    continue;
                }

                removed.Add(waiters[i]);
                waiters.RemoveAt(i);
            }
        }

        return removed;
    }

    /// <summary>From now on another agent may notify, so a run waits for what waits here, even without a timeout.</summary>
    public void CrossAgents()
    {
        List<Waiter> waiting;
        lock (criticalSection)
        {
            if (crossesAgents)
                return;

            crossesAgents = true;
            waiting = [.. waiters];
        }

        foreach (var waiter in waiting)
            (waiter as AsyncWaiter)?.HoldRun();
    }
}

internal abstract class Waiter(long byteIndex)
{
    public long ByteIndex { get; } = byteIndex;

    public bool OtherAgentMayWake { get; set; }

    /// <summary>Called by the agent that notifies, once the waiter is off the list.</summary>
    public abstract void Wake();
}

/// <summary>An agent blocked in <c>Atomics.wait</c>.</summary>
internal sealed class BlockedWaiter(long byteIndex) : Waiter(byteIndex)
{
    private readonly ManualResetEventSlim woken = new();

    public override void Wake() => woken.Set();

    /// <summary>Whether the waiter was woken before the timeout, which is in milliseconds.</summary>
    public bool Wait(double timeout)
    {
        var elapsed = System.Diagnostics.Stopwatch.StartNew();
        while (true)
        {
            // The event measures time in coarser steps than the clock a script reads, and may give up a little early.
            var left = timeout - elapsed.Elapsed.TotalMilliseconds;
            if (left <= 0)
                return woken.IsSet;

            if (woken.Wait((int)Math.Min(Math.Ceiling(left), int.MaxValue)))
                return true;
        }
    }
}

/// <summary>A promise of <c>Atomics.waitAsync</c>, with the agent it belongs to.</summary>
internal sealed class AsyncWaiter(long byteIndex, Action<JSValue> resolve) : Waiter(byteIndex)
{
    private readonly JSContext context = JSEngine.Current as JSContext;
    private readonly SynchronizationContext pump = SynchronizationContext.Current;
    private readonly CancellationTokenSource timer = new();
    private readonly TaskCompletionSource ended = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private int holdsRun;

    /// <summary>Makes the run of the realm's code that waits for its work wait for this. Called by the waiter's agent.</summary>
    public void HoldRun()
    {
        if (Interlocked.Exchange(ref holdsRun, 1) == 0)
            context?.OnHostWorkStarted(ended.Task);
    }

    public override void Wake()
    {
        timer.Cancel();
        // Realms of one agent have one pump; without a pump, a realm is an agent of its own.
        if (ReferenceEquals(JSEngine.Current, context) || pump is IJSJobPump && ReferenceEquals(SynchronizationContext.Current, pump))
            Resolve("ok");
        else
            ResolveInAgent("ok");
    }

    public void EndAfter(double timeout, WaiterList waiters)
    {
        HoldRun();
        _ = EndAfterAsync(timeout, waiters);
    }

    private async Task EndAfterAsync(double timeout, WaiterList waiters)
    {
        var elapsed = System.Diagnostics.Stopwatch.StartNew();
        try
        {
            // The delay measures time in coarser steps than the clock a script reads, and may end a little early.
            for (var left = timeout; left > 0; left = timeout - elapsed.Elapsed.TotalMilliseconds)
                await Task.Delay(TimeSpan.FromMilliseconds(Math.Min(Math.Ceiling(left), int.MaxValue)), timer.Token).ConfigureAwait(false);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (waiters.Remove(this))
            ResolveInAgent("timed-out");
    }

    private void Resolve(string result)
    {
        resolve(new String.JSString(result));
        ended.TrySetResult();
    }

    // EnqueueResolveInAgentJob: a job of the waiter's agent, whichever agent's pump this thread runs.
    private void ResolveInAgent(string result)
    {
        var current = SynchronizationContext.Current;
        using var realmScope = JSEngine.EnterContext(context);
        SynchronizationContext.SetSynchronizationContext(null);
        try
        {
            JSContext.PostJob(() => Resolve(result), pump);
        }
        catch (InvalidOperationException)
        {
            // The run whose pump the wait belongs to is over, and nothing is left to see the promise.
            ended.TrySetResult();
        }
        finally
        {
            SynchronizationContext.SetSynchronizationContext(current);
        }
    }
}
