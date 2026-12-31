using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading;
using Broiler.JavaScript.BuiltIns.Array.Typed;
using Broiler.JavaScript.BuiltIns.Null;
using Broiler.JavaScript.BuiltIns.Number;
using Broiler.JavaScript.BuiltIns.String;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Storage;

namespace BroilerJS;

/// <summary>
/// The agents behind <c>$262.agent</c> (test262's INTERPRETING.md): the one that runs the test, and those it starts. Each
/// started agent has a thread, a realm and a job pump of its own. What passes between two agents is the memory of a
/// SharedArrayBuffer, a number or BigInt, and the text of reports; no object of one realm reaches another.
/// </summary>
/// <param name="runAgent">Runs a script in a new realm on the calling thread, with the given object as its
/// <c>$262.agent</c>, until its jobs are done.</param>
/// <param name="stackBytes">The stack size of an agent's thread.</param>
internal sealed class Test262Agents(Action<string, Func<JSObject>> runAgent, int stackBytes)
{
    private sealed record Broadcast(SharedMemory Memory, JSValue Value);

    private sealed class Agent
    {
        public readonly Queue<Broadcast> Inbox = new();
        public bool Running;
        public bool Left;
    }

    // Guards everything below, and the agents' state; pulsed on every change.
    private readonly object gate = new();
    private readonly List<Agent> agents = [];
    private readonly Queue<string> reports = new();

    /// <summary><c>$262.agent</c> of the agent that runs the test, for the current realm.</summary>
    public JSObject CreateMainObject()
    {
        var agent = CreateCommonObject();
        Define(agent, "start", 1, (in Arguments a) =>
        {
            Start(a.Get1().StringValue);
            return JSUndefined.Value;
        });
        Define(agent, "broadcast", 2, (in Arguments a) =>
        {
            if (a.Get1() is not SharedArrayBuffer buffer)
                throw JSEngine.NewTypeError("$262.agent.broadcast requires a SharedArrayBuffer");

            var value = a.GetAt(1);
            if (!value.IsUndefined && !value.IsNumber && !value.IsBigInt)
                throw JSEngine.NewTypeError("$262.agent.broadcast takes a Number or a BigInt with the buffer");

            Send(new Broadcast(buffer.ShareMemory(), value));
            return JSUndefined.Value;
        });
        Define(agent, "getReport", 0, (in Arguments a) =>
        {
            lock (gate)
                return reports.TryDequeue(out var report) ? new JSString(report) : JSNull.Value;
        });
        return agent;
    }

    private JSObject CreateStartedObject(Agent self)
    {
        var agent = CreateCommonObject();
        Define(agent, "receiveBroadcast", 1, (in Arguments a) =>
        {
            var receiver = a.Get1();
            if (!receiver.IsFunction)
                throw JSEngine.NewTypeError("$262.agent.receiveBroadcast requires a function");

            var broadcast = Receive(self);
            receiver.InvokeFunction(new Arguments(JSUndefined.Value, new SharedArrayBuffer(broadcast.Memory), broadcast.Value));
            return JSUndefined.Value;
        });
        Define(agent, "report", 1, (in Arguments a) =>
        {
            var report = a.Get1().StringValue;
            lock (gate)
                reports.Enqueue(report);

            return JSUndefined.Value;
        });
        // The agent's thread ends when its script and jobs do, which may still be running: this only says that no broadcast
        // waits for it any more.
        Define(agent, "leaving", 0, (in Arguments a) =>
        {
            Leave(self);
            return JSUndefined.Value;
        });
        return agent;
    }

    private static JSObject CreateCommonObject()
    {
        var agent = new JSObject();
        Define(agent, "sleep", 1, static (in Arguments a) =>
        {
            var milliseconds = a.Get1().DoubleValue;
            if (milliseconds > 0)
                Thread.Sleep((int)Math.Min(Math.Ceiling(milliseconds), int.MaxValue));

            return JSUndefined.Value;
        });
        Define(agent, "monotonicNow", 0, static (in Arguments a)
            => new JSNumber(Stopwatch.GetElapsedTime(0).TotalMilliseconds));
        return agent;
    }

    private static void Define(JSObject target, string name, int length, JSFunctionDelegate function)
        => target[KeyStrings.GetOrCreate(name)] = JSValue.CreateFunction(function, name, length: length);

    // Returns once the agent is about to run its script.
    private void Start(string source)
    {
        var agent = new Agent();
        lock (gate)
            agents.Add(agent);

        // An agent the test leaves behind, blocked or running, does not keep the process.
        new Thread(() => Run(agent, source), stackBytes) { IsBackground = true, Name = "$262.agent" }.Start();

        lock (gate)
        {
            while (!agent.Running && !agent.Left)
                Monitor.Wait(gate);
        }
    }

    private void Run(Agent agent, string source)
    {
        try
        {
            runAgent(source, () =>
            {
                var @object = CreateStartedObject(agent);
                lock (gate)
                {
                    agent.Running = true;
                    Monitor.PulseAll(gate);
                }

                return @object;
            });
        }
        catch (Exception ex)
        {
            // The test may be waiting for a report that will not come, so the reason is written now.
            Console.Error.WriteLine($"$262.agent: {(ex is JSException error ? Program.DescribeUncaughtError(error) : ex.ToString())}");
            Environment.ExitCode = 1;
        }
        finally
        {
            Leave(agent);
        }
    }

    private void Leave(Agent agent)
    {
        lock (gate)
        {
            agent.Left = true;
            agent.Inbox.Clear();
            agents.Remove(agent);
            Monitor.PulseAll(gate);
        }
    }

    // Blocks until every agent that has not left has taken the message.
    private void Send(Broadcast broadcast)
    {
        lock (gate)
        {
            foreach (var agent in agents)
                agent.Inbox.Enqueue(broadcast);

            Monitor.PulseAll(gate);
            while (agents.Exists(agent => agent.Inbox.Contains(broadcast)))
                Monitor.Wait(gate);
        }
    }

    private Broadcast Receive(Agent agent)
    {
        lock (gate)
        {
            Broadcast broadcast;
            while (!agent.Inbox.TryDequeue(out broadcast))
                Monitor.Wait(gate);

            Monitor.PulseAll(gate);
            return broadcast;
        }
    }
}
