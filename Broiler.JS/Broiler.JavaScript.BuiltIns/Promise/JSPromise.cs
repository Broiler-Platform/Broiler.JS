using Broiler.JavaScript.BuiltIns.Function;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Engine.Extensions;
using Broiler.JavaScript.ExpressionCompiler;
using Broiler.JavaScript.ExpressionCompiler.Core;
using Broiler.JavaScript.Runtime;
using System;
using System.Collections.Concurrent;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Broiler.JavaScript.BuiltIns.Promise;



[JSFunctionGenerator("Promise")]
public partial class JSPromise : JSObject, IJSPromise
{
    internal enum PromiseState
    {
        Pending,
        Resolved,
        Rejected
    }

    private enum ReactionType
    {
        Resolve,
        Reject
    }

    private class Reaction
    {
        public JSPromise Promise;
        public ReactionType Type;
        public JSFunctionDelegate Handler;

        // Where the reaction job is dispatched when it is not this promise's own capture: an
        // Await's resumption, which belongs to the pump the await ran on (see PostJob).
        public SynchronizationContext Context;
    }

    internal PromiseState state = PromiseState.Pending;

    /// <summary>
    /// The spec's [[PromiseIsHandled]]: set once any reaction is attached, and the difference
    /// between a rejection nobody is listening for and one that is somebody's job.
    /// </summary>
    private bool isHandled;

    /// <summary>Sets [[PromiseIsHandled]] for a caller that takes the rejection itself (EvaluateModuleSync).</summary>
    public void MarkHandled()
    {
        isHandled = true;
        JSPromiseRejectionTracker.Handled(this);
    }

    private Sequence<Reaction> thenList;
    private Sequence<Reaction> rejectList;
    JSFunction resolveFunction;
    JSFunction rejectFunction;
    internal JSValue result = JSUndefined.Value;

    static long nextPromiseID = 1;

    long promiseID;
    ConcurrentDictionary<long, JSValue> pending;

    private static SynchronizationContext CaptureSynchronizationContext()
        => SynchronizationContext.Current
            ?? (JSEngine.Current as JSContext)?.synchronizationContext;

    /// <summary>
    /// .Net removes promises aggressively via
    /// garbage collection... so all promises
    /// till resolved/failed are stored in 
    /// global list
    /// </summary>
    private void RegisterPromise()
    {
        promiseID = Interlocked.Increment(ref nextPromiseID);

        pending = (JSEngine.Current as JSContext)?.PendingPromises;
        pending.TryAdd(promiseID, this);
    }

    // Engine-created promises (Promise.resolve/reject internals, dynamic import,
    // async functions, .then results) must carry the intrinsic %Promise.prototype%,
    // not the current global `Promise.prototype` (which user code may have reassigned).
    // The parameterless constructor resolves the prototype eagerly from the global, so
    // re-pin it to the captured intrinsic here. A no-op when they are the same object.
    private void PinIntrinsicPrototype()
    {
        if ((JSEngine.Current as JSContext)?.IntrinsicPromisePrototype is JSObject intrinsic)
            BasePrototypeObject = intrinsic;
    }

    internal JSPromise(JSValue value, PromiseState state) : this()
    {
        PinIntrinsicPrototype();
        InitPromise();
        this.state = state;
        result = value;

        // Born rejected, which never passes through Reject: this is how Promise.reject and an async
        // function that throws before its first await both produce their promise. Tracking only
        // Reject would miss the two commonest unhandled rejections a page produces.
        if (state == PromiseState.Rejected)
            JSPromiseRejectionTracker.Rejected(this, value);
    }

    /// <summary>
    /// Promise must stay alive till resolved...
    /// </summary>
    /// <param name="value"></param>
    public JSPromise(Task<JSValue> value) : this()
    {
        PinIntrinsicPrototype();
        sc = CaptureSynchronizationContext();
        RegisterPromise();
        value.ContinueWith((t) =>
        {
            if (t.IsCompleted)
            {
                if (t.IsFaulted)
                {
                    Reject(JSException.ErrorFrom(t.Exception));
                    return;
                }

                Resolve(t.Result);
            }
            else
            {
                Reject(JSException.ErrorFrom(t.Exception));
            }
        });
    }

    [JSExport(Length = 1)]
    public JSPromise(in Arguments a) : base()
    {
        if (JSEngine.NewTarget == null && (JSEngine.Current as IJSExecutionContext)?.CurrentNewTarget == null)
            throw JSEngine.NewTypeError("Promise constructor requires 'new'");

        JSValue @delegate = a.Get1();
        if (!@delegate.IsFunction)
            throw JSEngine.NewTypeError("Promise resolver is not a function");

        InitPromise();
        try
        {
            // §27.2.3.1 step 9: Call(executor, undefined, «resolve, reject»). The executor
            // runs with an undefined this value — in sloppy mode it is then substituted with
            // the global object, in strict mode it stays undefined — never the Promise itself.
            @delegate.InvokeFunction(new Arguments(JSUndefined.Value, resolveFunction, rejectFunction));
        }
        catch (Exception ex)
        {
            rejectFunction.InvokeFunction(new Arguments(JSUndefined.Value, JSException.JSErrorFrom(ex)));
        }
    }

    public JSPromise(JSPromiseDelegate @delegate) : this()
    {
        PinIntrinsicPrototype();
        InitPromise();
        try
        {
            @delegate((v) => resolveFunction.Call(JSUndefined.Value, v), (v) => rejectFunction.Call(JSUndefined.Value, v));
        }
        catch (Exception ex)
        {
            rejectFunction.InvokeFunction(new Arguments(JSUndefined.Value, JSException.JSErrorFrom(ex)));
        }
    }

    /// <summary>
    /// CreateResolvingFunctions (27.2.1.3): the two share one [[AlreadyResolved]], so that only the first call of either
    /// counts, also where it resolved the promise with a thenable that has not settled yet.
    /// </summary>
    private (JSFunction Resolve, JSFunction Reject) CreateResolvingFunctions()
    {
        var alreadyResolved = false;
        var resolve = new JSFunction((in Arguments a) =>
        {
            if (!alreadyResolved)
            {
                alreadyResolved = true;
                Resolve(a.Get1());
            }

            return JSUndefined.Value;
        }, "resolve", "function resolve() { [native code] }", length: 1, createPrototype: false);
        resolve.SetNameProperty(string.Empty);

        var reject = new JSFunction((in Arguments a) =>
        {
            if (!alreadyResolved)
            {
                alreadyResolved = true;
                Reject(a.Get1());
            }

            return JSUndefined.Value;
        }, "reject", "function reject() { [native code] }", length: 1, createPrototype: false);
        reject.SetNameProperty(string.Empty);
        return (resolve, reject);
    }

    private void InitPromise()
    {
        // to improve speed of promise, we will add then/catch here...
        sc = CaptureSynchronizationContext();

        RegisterPromise();

        (resolveFunction, rejectFunction) = CreateResolvingFunctions();

    }

    /// <summary>
    /// This prevents garbage collection
    /// </summary>
    public JSPromise Parent { get; }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Resolve(JSValue value)
    {
        if (state != PromiseState.Pending)
            return;

        if (value == this)
        {
            Reject(JSEngine.NewTypeError("A promise cannot be resolved with itself").Error);
            return;
        }

        pending.TryRemove(promiseID, out var __);

        // get then...
        if (value.IsObject)
        {
            JSValue then;
            try
            {
                then = value[KeyStrings.then];
            }
            catch (Exception ex)
            {
                Reject(JSException.ErrorFrom(ex));
                return;
            }

            if (then.IsFunction)
            {
                // do what....
                Post(() =>
                {
                    // NewPromiseResolveThenableJob makes a pair of its own: the pair that led here has done its work,
                    // and this one ignores what `then` does after it has called either.
                    var (resolveOnce, rejectOnce) = CreateResolvingFunctions();
                    try
                    {
                        then.Call(value, resolveOnce, rejectOnce);
                    }
                    catch (Exception ex)
                    {
                        rejectOnce.Call(JSUndefined.Value, JSException.JSErrorFrom(ex));
                    }
                });
                return;
            }
        }

        Sequence<Reaction> toPost;
        lock (settleGate)
        {
            // Re-checked under the gate: the test at the top of this method is only a fast path,
            // and two threads reaching here would otherwise both transition and both drain.
            if (state != PromiseState.Pending)
                return;

            // Result before state, so a reader that sees Resolved cannot read a stale result.
            result = value;
            state = PromiseState.Resolved;

            toPost = thenList;
            thenList = null;
        }

        // Posted outside the gate: a reaction runs user JavaScript, which may re-enter this
        // promise, and holding the gate across that would deadlock on it.
        if (toPost != null)
            foreach (var t in toPost)
                Post(t);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void Reject(JSValue value)
    {
        if (state != PromiseState.Pending)
            return;

        Sequence<Reaction> toPost;
        lock (settleGate)
        {
            if (state != PromiseState.Pending)
                return;

            result = value;
            state = PromiseState.Rejected;

            toPost = rejectList;
            rejectList = null;
        }

        pending.TryRemove(promiseID, out var __);

        // Nothing is waiting on this one: collect it as a candidate "Uncaught (in promise)". It is
        // only a candidate, because a handler may still arrive in this turn — see
        // JSPromiseRejectionTracker for why the report cannot be raised here.
        if (!isHandled)
            JSPromiseRejectionTracker.Rejected(this, value);

        if (toPost != null)
            foreach (var t in toPost)
                Post(t);
    }

    private TaskCompletionSource<JSValue> taskCompletion = null;
    private SynchronizationContext sc;

    /// <summary>
    /// Guards the settle: the state transition and the taking of the reaction lists in
    /// <see cref="Broiler.JavaScript.BuiltIns.Promise.JSPromise.Resolve(Broiler.JavaScript.Runtime.JSValue)"/>/<see cref="Broiler.JavaScript.BuiltIns.Promise.JSPromise.Reject(Broiler.JavaScript.Runtime.JSValue)"/>, against the state test and the registration in
    /// <see cref="Broiler.JavaScript.BuiltIns.Promise.JSPromise.Then(Broiler.JavaScript.Runtime.JSFunctionDelegate, Broiler.JavaScript.Runtime.JSFunctionDelegate, Broiler.JavaScript.BuiltIns.Promise.JSPromise)"/>. Those two are the pair that must not interleave — see the comment in
    /// <c>Then</c> for what a stranded reaction costs.
    /// </summary>
    /// <remarks>
    /// A promise is normally settled and observed on one JavaScript thread, which is why this was
    /// not needed for years. It is not guaranteed: <c>Task</c> is reached from host code — module
    /// loading awaits a module body's completion promise there — outside the execution scope that
    /// serialises JavaScript, so a host thread can be inside <c>Then</c> while a job settles the
    /// same promise. Reactions are posted outside the gate, so a handler that re-enters this
    /// promise cannot deadlock on it.
    /// </remarks>
    private readonly object settleGate = new();

    public Task<JSValue> Task
    {
        get
        {
            if (state == PromiseState.Resolved)
                return System.Threading.Tasks.Task.FromResult(result);

            if (state == PromiseState.Rejected)
                throw JSException.FromValue(result);

            if (taskCompletion == null)
            {
                taskCompletion = new TaskCompletionSource<JSValue>();
                Then((in Arguments a) =>
                {
                    taskCompletion.TrySetResult(a.Get1());
                    return JSUndefined.Value;
                }, (in Arguments a) =>
                {
                    taskCompletion.TrySetException(JSException.FromValue(result));
                    return JSUndefined.Value;
                });
            }

            return taskCompletion.Task;
        }
    }

    public override bool ConvertTo(Type type, out object value)
    {
        if (type == typeof(Task<JSValue>) || type == typeof(Task))
        {
            value = Task;
            return true;
        }

        if (type.IsConstructedGenericType)
        {
            if (type.GetGenericTypeDefinition() == typeof(Task<>))
            {
                value = JSPromiseExtensions.ToTaskInternal(this, type);
                return true;
            }
        }

        return base.ConvertTo(type, out value);
    }

    /// <summary>
    /// PerformPromiseThen with host reactions: <paramref name="onFulfilled"/> or
    /// <paramref name="onRejected"/> runs as a promise job when this promise settles, and this
    /// promise is marked handled. The reactions are the promise's own, so a user-modified
    /// <c>Promise.prototype.then</c> is never consulted.
    /// </summary>
    public void AddReactions(JSFunctionDelegate onFulfilled, JSFunctionDelegate onRejected)
        => Then(onFulfilled, onRejected);

    /// <summary>
    /// PromiseResolve(%Promise%, <paramref name="value"/>): a native promise whose
    /// <c>constructor</c> is the realm's intrinsic %Promise% as is, anything else a new promise
    /// resolved with it (a thenable's <c>then</c> is then called in a job). The <c>constructor</c>
    /// read is observable and may throw.
    /// </summary>
    internal static JSPromise PromiseResolveIntrinsic(JSValue value)
    {
        if (value is JSPromise promise
            && ReferenceEquals(promise[KeyStrings.constructor], Intrinsics.Constructor(KeyStrings.Promise)))
            return promise;

        var created = new JSPromise();
        created.PinIntrinsicPrototype();
        created.InitPromise();
        created.Resolve(value);
        return created;
    }

    /// <summary>
    /// The PerformPromiseThen of Await (§27.7.5.3): <paramref name="onFulfilled"/> or
    /// <paramref name="onRejected"/> runs in the reaction job itself, with no derived promise, and
    /// the job is dispatched to <paramref name="continuationContext"/> — the pump the await ran
    /// on — when this promise's own capture is not one.
    /// </summary>
    internal void AwaitReaction(Action<JSValue> onFulfilled, Action<JSValue> onRejected, SynchronizationContext continuationContext)
    {
        isHandled = true;
        JSPromiseRejectionTracker.Handled(this);

        var resolved = new Reaction
        {
            Type = ReactionType.Resolve,
            Handler = (in Arguments a) => { onFulfilled(a.Get1()); return JSUndefined.Value; },
            Context = continuationContext,
        };
        var rejected = new Reaction
        {
            Type = ReactionType.Reject,
            Handler = (in Arguments a) => { onRejected(a.Get1()); return JSUndefined.Value; },
            Context = continuationContext,
        };

        Register(resolved, rejected);
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal JSValue Then(JSFunctionDelegate resolve, JSFunctionDelegate fail, JSPromise @return = null)
    {
        // @return ??= new JSPromise();
        if (@return == null)
        {
            @return = new JSPromise();
            @return.InitPromise();
        }

        // PerformPromiseThen sets [[PromiseIsHandled]] whether or not an onRejected was supplied:
        // with none, the rejection is forwarded to @return, and it is @return that is then the
        // unhandled one. That is what makes `p.then(f)` on a rejecting p report against the derived
        // promise, exactly as a browser does.
        isHandled = true;
        JSPromiseRejectionTracker.Handled(this);

        var resolved = new Reaction { Promise = @return, Type = ReactionType.Resolve, Handler = resolve };
        var rejected = new Reaction { Promise = @return, Type = ReactionType.Reject, Handler = fail };
        Register(resolved, rejected);
        return @return;
    }

    private void Register(Reaction resolved, Reaction rejected)
    {
        // Registering has to be atomic with the settle, or the reaction is silently stranded:
        // read Pending here, have Resolve transition and drain the list in between, and the Add
        // below lands in a list nothing will drain again. Nobody posts the reaction, the
        // TaskCompletionSource behind `Task` never completes, and an await on it waits for the
        // rest of the process — a module body's completion promise, above all.
        Reaction settled = null;
        lock (settleGate)
        {
            if (state == PromiseState.Pending)
            {
                rejectList ??= [];
                thenList ??= [];
                rejectList.Add(rejected);
                thenList.Add(resolved);
            }
            else
            {
                settled = state == PromiseState.Resolved ? resolved : rejected;
            }
        }

        // Outside the gate, for the same reason Resolve posts outside it.
        if (settled != null)
            Post(settled);
    }

    private void Post(Reaction reaction) => JSContext.PostJob(() =>
    {
        if (reaction.Handler != null)
        {
            try
            {
                // A handler of the engine's own may be a function's raw delegate, so the
                // proper-tail-call trampoline has to be run here: a body that ENDS IN A CALL
                // compiles to a JSTailCall sentinel that its caller is required to force. Left
                // unforced the sentinel was simply resolved into the derived promise.
                var handlerResult = JSTailCall.Resolve(
                    reaction.Handler(new Arguments(JSUndefined.Value, result)));
                reaction.Promise?.Resolve(handlerResult);
            }
            catch (Exception ex)
            {
                reaction.Promise?.Reject(JSException.JSErrorFrom(ex));
            }
        }
        else if (reaction.Type == ReactionType.Resolve)
        {
            reaction.Promise?.Resolve(result ?? JSUndefined.Value);
        }
        else
        {
            reaction.Promise?.Reject(result ?? JSUndefined.Value);
        }
    }, reaction.Context is IJSJobPump ? reaction.Context : sc);

    // A reaction runs user JavaScript, so where it is dispatched decides whether two threads can
    // execute JavaScript in one context at once. JSContext.PostJob owns that decision; the captured
    // `sc` is no longer consulted here, because "a context is present" was never the same claim as
    // "that context is the JavaScript thread" — see IJSJobPump.
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private void Post(Action action) => JSContext.PostJob(action, sc);
}
