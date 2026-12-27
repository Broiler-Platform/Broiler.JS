using System;
using Broiler.JavaScript.ExpressionCompiler.ClosureSeparator;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Storage;

namespace Broiler.JavaScript.LinqExpressions.LinqExpressions.GeneratorsV2;

public delegate GeneratorState JSGeneratorDelegateV2(ClrGeneratorV2 generator, in Arguments a, int nextJump, JSValue nextValue, Exception ex);

public class GeneratorState(JSValue value, int nextJump, bool isValueDelegate, bool isAwait = false)
{
    public readonly bool HasValue = value != null;
    public readonly JSValue Value = value;
    public readonly bool IsValueDelegate = isValueDelegate;
    public readonly int NextJump = nextJump;

    // True when this suspension is an internal `await` (see BYieldExpression.IsAwait).
    // The async-generator driver awaits the value and resumes without surfacing it.
    public readonly bool IsAwait = isAwait;
}

/// <summary>
/// Signals a generator "return" completion injected by <c>Generator.prototype.return</c>.
/// It unwinds the suspended generator like an exception so enclosing <c>finally</c>
/// blocks (and IteratorClose) run, but it is not catchable by user <c>catch</c>
/// clauses and is converted back into a normal <c>{ value, done:true }</c> result at
/// the generator boundary.
/// </summary>
public sealed class GeneratorReturnCompletion(JSValue value) : Exception
{
    public readonly JSValue Value = value;
}


public class TryBlock
{
    public int Catch;
    public int Finally;
    public int End;
    public bool CatchBegan;
    public bool FinallyBegan;
    public TryBlock Parent;

    // The completion (a real exception, or a GeneratorReturnCompletion standing in for
    // a `return`) that this region's `finally` must re-raise when it completes normally.
    // Stored per region — not in a single generator-wide field — so that a `finally`
    // nested inside another region's `finally` does not clobber the outer pending
    // completion while it unwinds (see EndFinally / UnwindException).
    public Exception PendingError;

    // A break/continue that left this region's try or catch block, as the number of its target
    // in the region's dispatch: the finally runs first, then EndFinally hands the jump back.
    public int PendingJump;
}

public class ClrGeneratorV2(JSValue generator, JSGeneratorDelegateV2 @delegate, Arguments arguments, bool asyncGenerator = false, bool strict = false)
{
    // A generator or async function runs its body during Next (initial priming and every
    // resume), not during the InvokeFunction call that created it, so the strict-mode runtime
    // flag the base JSFunction.InvokeFunction would establish is not in effect here. Carry the
    // function's own strict flag and re-enter it around each body step, so a failed [[Set]]
    // inside a strict generator/async body throws as it must (§10.1.11 sink, ordinary [[Set]]).
    private readonly bool strict = strict;

    // The strictness the body was suspended under: its own, or strict inside a class's superclass expression or computed
    // key in a sloppy body, which JSEngine.SetStrictMode marks.
    private bool suspendedStrict = strict;

    public FrameToken StackItem;

    // The generator function, or an async function's inner one, whose body this runs.
    internal JSValue Function => generator;

    private Exception injectedException = null;

    internal void InjectException(Exception ex) => injectedException = ex;

    public Box[] Variables;
    private IElementEnumerator delegatedEnumerator;
    private JSValue delegatedCompletionValue;
    private bool delegatedNeedsInitialNext;

    public IJSExecutionContext Context = JSEngine.Current as IJSExecutionContext;

    internal bool IsAsyncGenerator => asyncGenerator;
    internal IElementEnumerator DelegatedEnumerator => delegatedEnumerator;

    public bool IsFinished;
    public int NextJump;

    // Set by Next() each time it surfaces a suspension: true when the suspension is
    // an internal `await` (GeneratorState.IsAwait), false for a user `yield` (incl.
    // yield* delegation). Consulted only by the async-generator driver.
    internal bool LastYieldWasAwait;

    // When a `yield*` delegated to a JSIterator surfaces a result, this holds the
    // iterator's *raw* result object so it can be re-yielded to the consumer
    // without re-boxing (per GeneratorYield(innerResult)). Null for ordinary yields.
    internal JSValue DelegatedRawResult;

    internal bool HasDelegatedEnumerator => delegatedEnumerator != null;

    // `yield*` in an async generator over an async iterator (§15.5.5, generatorKind async). Each
    // call to the delegate's next/throw/return is surfaced as an internal await of its result
    // (LastYieldWasAwait), and the settled result is read when the driver resumes the body with
    // it: done completes the `yield*` (or, after return(), the generator), otherwise its value is
    // surfaced as a yield (LastYieldWasAsyncDelegateValue) that is not awaited again
    // (AsyncGeneratorYield(? IteratorValue(innerResult))).
    private IAsyncDelegateIterator asyncDelegate;
    private AsyncDelegatePending asyncDelegatePending;
    private AsyncDelegateReceived asyncDelegateReceived;
    private JSValue asyncDelegateReceivedValue;

    private enum AsyncDelegatePending { None, Step, Return, CloseForThrow, ReturnValue }

    private enum AsyncDelegateReceived { Resume, Next, Throw, Return }

    internal bool HasAsyncDelegate => asyncDelegate != null;

    // The body is suspended at an await of the delegate's result; a rejection of it is thrown
    // into the body at the `yield*` without calling the delegate's throw().
    internal bool IsAwaitingAsyncDelegate => asyncDelegatePending != AsyncDelegatePending.None;

    // Set when the surfaced suspension is a value of an async `yield*` delegate.
    internal bool LastYieldWasAsyncDelegateValue;

    // Routes a throw()/return() request made while an async `yield*` delegate is suspended at its
    // yield to the delegate on the next step.
    internal void ReceiveAsyncDelegateThrow(JSValue value)
    {
        asyncDelegateReceived = AsyncDelegateReceived.Throw;
        asyncDelegateReceivedValue = value;
    }

    internal void ReceiveAsyncDelegateReturn(JSValue value)
    {
        asyncDelegateReceived = AsyncDelegateReceived.Return;
        asyncDelegateReceivedValue = value;
    }

    // The awaited delegate result rejected: the `yield*` completes with that throw.
    internal void FailAsyncDelegate(Exception ex)
    {
        EndAsyncDelegation();
        InjectException(ex);
    }

    private void EndAsyncDelegation()
    {
        asyncDelegate = null;
        asyncDelegatePending = AsyncDelegatePending.None;
        asyncDelegateReceived = AsyncDelegateReceived.Resume;
        asyncDelegateReceivedValue = null;
    }

    // A non-zero NextJump means the generator is parked at a `yield` resume point
    // (yield jump ids start at 1). NextJump == 0 is the suspended-start state, where
    // `return()` must complete the generator without running its body.
    internal bool IsSuspendedAtYield => NextJump != 0 && !IsFinished;

    // this is null...
    public TryBlock Root;

    private IElementEnumerator GetDelegatedEnumerator(JSValue value)
        => asyncGenerator
            ? value.GetAsyncIterableEnumerator()
            : value.GetIterableEnumerator();

    public void InitVariables(int i) => Variables ??= new Box[i];

    public Box<T> GetVariable<T>(int i)
    {
        var b = Variables[i];
        if (b == null)
        {
            b = new Box<T>();
            Variables[i] = b;
        }

        return b as Box<T>;
    }

    /// <summary>
    /// Gives the variable a new box, which a block entered again needs for a variable its closures
    /// refer to: those of its earlier entries keep the box they were created with.
    /// </summary>
    public Box<T> NewVariable<T>(int i)
    {
        var b = new Box<T>();
        Variables[i] = b;
        return b;
    }

    internal void Next(JSValue next, out JSValue value, out bool done)
    {
        // Run this body step under the function's own strict-mode flag (see `strict`). A
        // suspension at `yield`/`await` returns out of here and disposes the scope, so the
        // consumer's code between steps keeps its own strictness; the next step re-enters.
        var consumerStrict = JSEngine.IsStrictMode;
        JSEngine.SetStrictMode(suspendedStrict);
        try
        {
            NextCore(next, out value, out done);
            suspendedStrict = JSEngine.IsStrictMode;
        }
        catch (GeneratorReturnCompletion grc)
        {
            // A return completion — the body's own `return`, or one injected by
            // Generator.prototype.return — unwound through every enclosing `finally`
            // block without being overridden. The generator completes with it. It is
            // normally delivered without being thrown (UnwindException, EndFinally), so
            // this only catches one that is thrown anyway.
            done = true;
            value = grc.Value ?? JSUndefined.Value;
        }
        finally
        {
            JSEngine.SetStrictMode(consumerStrict);
        }
    }

    private void NextCore(JSValue next, out JSValue value, out bool done)
    {
        GeneratorState v = null;
        LastYieldWasAwait = false;
        LastYieldWasAsyncDelegateValue = false;
        DelegatedRawResult = null;
        while (true)
        {
            if (asyncDelegate != null)
            {
                if (StepAsyncDelegate(ref next, out value))
                {
                    done = false;
                    return;
                }

                // The delegation ended: resume the body with `next` (the `yield*` value), or with
                // the exception or return completion StepAsyncDelegate injected.
            }
            else if (delegatedEnumerator != null)
            {
                try
                {
                    if (delegatedEnumerator is JSIterator iterator)
                    {
                        var delegatedNextValue = delegatedNeedsInitialNext
                            ? JSUndefined.Value
                            : next ?? JSUndefined.Value;
                        delegatedNeedsInitialNext = false;
                        // `yield*` re-yields the delegated iterator's result object
                        // as-is (without re-boxing into a fresh {value,done}); keep
                        // the raw result so the consumer observes the same object.
                        if (iterator.MoveNextRaw(delegatedNextValue, out var rawResult))
                        {
                            delegatedEnumerator = iterator;
                            DelegatedRawResult = rawResult;
                            // §27.5.3.7 step 7.b.iii: while the delegated iterator is NOT
                            // done, a SYNC `yield*` performs GeneratorYield on the raw
                            // result object and must NOT read its `value` property — the
                            // consumer surfaces DelegatedRawResult unchanged and ignores
                            // `value`, so reading it would fire an observable `value` getter
                            // on every incomplete step. An async `yield*` (AsyncGeneratorYield)
                            // does observe and await the value, so it is still read there.
                            value = asyncGenerator ? rawResult[KeyStrings.value] : JSUndefined.Value;
                            done = false;
                            return;
                        }

                        delegatedEnumerator = iterator;
                        // The delegated iterator is exhausted; its result's `value`
                        // holds the return value, which becomes the result of the
                        // `yield*` expression resumed below.
                        delegatedCompletionValue = rawResult[KeyStrings.value];
                    }
                    else if (delegatedEnumerator.MoveNext(out value))
                    {
                        done = false;
                        return;
                    }
                }
                catch (Exception ex)
                {
                    delegatedEnumerator = null;
                    delegatedCompletionValue = null;
                    InjectException(ex);
                    continue;
                }

                delegatedEnumerator = null;
                // The sent value was already consumed by the delegated iterator;
                // the `yield*` expression must now resume with the delegate's
                // completion value instead.
                next = delegatedCompletionValue;
                delegatedCompletionValue = null;
            }

            // Iteration and a next() without an argument send no value: the `yield` the body is
            // suspended at evaluates to undefined, whatever an earlier step sent (§27.5.3.3).
            v = GetNext(NextJump, next ?? JSUndefined.Value);
            NextJump = v.NextJump;

            if (v.HasValue)
            {
                if (v.IsValueDelegate)
                {
                    try
                    {
                        var enumerator = GetDelegatedEnumerator(v.Value);
                        if (asyncGenerator && enumerator is IAsyncDelegateIterator { IsAsyncIterator: true } asyncIterator)
                        {
                            asyncDelegate = asyncIterator;
                            // The first step sends undefined, whatever resumed the body.
                            asyncDelegateReceived = AsyncDelegateReceived.Next;
                            asyncDelegateReceivedValue = JSUndefined.Value;
                            continue;
                        }

                        delegatedEnumerator = enumerator;
                        delegatedNeedsInitialNext = true;
                    }
                    catch (Exception ex)
                    {
                        InjectException(ex);
                        continue;
                    }

                    continue;
                }

                value = v.Value;

                if (v.NextJump == 0 || v.NextJump == -1)
                {
                    // A `return` / end completion. Any enclosing `finally` blocks have
                    // already been run by GetNext (which routes a return completion
                    // through the finally chain, honoring override and yields), so the
                    // value here is final.
                    done = true;
                    return;
                }

                LastYieldWasAwait = v.IsAwait;
                done = false;
                return;
            }

            done = true;
            value = default;
            return;
        }
    }

    // One step of an async `yield*`. Returns true with the value to surface — the delegate's
    // pending result, as an internal await, or a delegated value, as a yield — or false when the
    // delegation has ended, with `next` set to the `yield*` value or a completion injected.
    private bool StepAsyncDelegate(ref JSValue next, out JSValue value)
    {
        var pending = asyncDelegatePending;
        if (pending != AsyncDelegatePending.None)
        {
            // Resumed with the settled result of the awaited delegate call.
            asyncDelegatePending = AsyncDelegatePending.None;
            var settled = next ?? JSUndefined.Value;
            next = null;
            value = null;
            try
            {
                switch (pending)
                {
                    case AsyncDelegatePending.ReturnValue:
                        // No return() on the delegate: return completion of Await(received).
                        EndAsyncDelegation();
                        InjectException(new GeneratorReturnCompletion(settled));
                        return false;

                    case AsyncDelegatePending.CloseForThrow:
                        // AsyncIteratorClose after a throw() the delegate cannot take, then the
                        // protocol violation.
                        EndAsyncDelegation();
                        if (!settled.IsObject)
                            throw JSValue.NewTypeError("Iterator return result is not an object");

                        throw JSValue.NewTypeError("Iterator does not provide a throw method");
                }

                if (!settled.IsObject)
                    throw JSValue.NewTypeError("Iterator result is not an object");

                if (settled[KeyStrings.done].BooleanValue)
                {
                    var completion = settled[KeyStrings.value];
                    EndAsyncDelegation();
                    if (pending == AsyncDelegatePending.Return)
                    {
                        InjectException(new GeneratorReturnCompletion(completion));
                        return false;
                    }

                    // The `yield*` expression completes with the delegate's return value.
                    next = completion;
                    return false;
                }

                value = settled[KeyStrings.value];
                LastYieldWasAsyncDelegateValue = true;
                return true;
            }
            catch (Exception ex)
            {
                EndAsyncDelegation();
                InjectException(ex);
                return false;
            }
        }

        // Resumed by a request while the delegate is suspended at its yield (or just started).
        var received = asyncDelegateReceived;
        var receivedValue = received == AsyncDelegateReceived.Resume
            ? next ?? JSUndefined.Value
            : asyncDelegateReceivedValue ?? JSUndefined.Value;
        asyncDelegateReceived = AsyncDelegateReceived.Resume;
        asyncDelegateReceivedValue = null;
        next = null;

        try
        {
            JSValue result;
            switch (received)
            {
                case AsyncDelegateReceived.Throw:
                    if (asyncDelegate.TryDelegateThrow(receivedValue, out result))
                    {
                        asyncDelegatePending = AsyncDelegatePending.Step;
                    }
                    else if (asyncDelegate.TryDelegateReturn(JSUndefined.Value, out result))
                    {
                        asyncDelegatePending = AsyncDelegatePending.CloseForThrow;
                    }
                    else
                    {
                        EndAsyncDelegation();
                        InjectException(JSValue.NewTypeError("Iterator does not provide a throw method"));
                        value = null;
                        return false;
                    }
                    break;

                case AsyncDelegateReceived.Return:
                    if (asyncDelegate.TryDelegateReturn(receivedValue, out result))
                    {
                        asyncDelegatePending = AsyncDelegatePending.Return;
                    }
                    else
                    {
                        result = receivedValue;
                        asyncDelegatePending = AsyncDelegatePending.ReturnValue;
                    }
                    break;

                default:
                    result = asyncDelegate.DelegateNext(receivedValue);
                    asyncDelegatePending = AsyncDelegatePending.Step;
                    break;
            }

            value = result ?? JSUndefined.Value;
            LastYieldWasAwait = true;
            return true;
        }
        catch (Exception ex)
        {
            EndAsyncDelegation();
            InjectException(ex);
            value = null;
            return false;
        }
    }

    internal bool TryThrowDelegated(JSValue value, out JSValue iteratorResult)
    {
        if (delegatedEnumerator is JSIterator iterator)
            return iterator.TryThrow(value, out iteratorResult);

        iteratorResult = default;
        return false;
    }

    internal bool TryReturnDelegated(JSValue value, out JSValue iteratorResult)
    {
        if (delegatedEnumerator is JSIterator iterator)
        {
            iteratorResult = iterator.Return(value);
            return true;
        }

        iteratorResult = default;
        return false;
    }

    internal void EndDelegation(JSValue completionValue = null)
    {
        delegatedEnumerator = null;
        delegatedCompletionValue = completionValue;
        delegatedNeedsInitialNext = false;
    }

    private GeneratorState GetNext(int nextJump, JSValue lastValue, Exception nextExp = null)
    {
        // An abrupt completion injected while the body was suspended (throw(), return(), a
        // rejected await, a return that still has finally blocks to run) is delivered by
        // unwinding the try regions directly. That is exactly what throwing it into the catch
        // below would do, without raising a .NET exception for ordinary control flow.
        var ie = injectedException;
        if (ie != null)
        {
            injectedException = null;
            return UnwindException(ie, lastValue);
        }

        try
        {
            var r = @delegate(this, in arguments, nextJump, lastValue, nextExp);

            // this is case of try end and catch end...
            if (!r.HasValue && r.NextJump > 0)
            {
                var s = GetNext(r.NextJump, lastValue);
                return s;
            }

            // A `return` completion (a value carried with NextJump == -1) that is still
            // inside one or more try regions with an un-run `finally` must run those
            // finally blocks before the generator finishes. A finally may override the
            // return (its own return/break/continue/throw) or yield. Drive this through
            // the same unwinding path as Generator.prototype.return: inject a return
            // completion and let UnwindException run the finally chain. The result is a
            // yield suspension (surfaced), an overriding completion, or — when no finally
            // overrides — the return itself, once every finally has run (see EndFinally).
            if (r.HasValue && r.NextJump == -1 && HasUnbegunFinally())
            {
                InjectException(new GeneratorReturnCompletion(r.Value));
                return GetNext(0, r.Value);
            }

            return r;
        }
        catch (Exception ex)
        {
            return UnwindException(ex, lastValue);
        }
    }

    // True when some enclosing try region still has a `finally` that has not begun
    // running — i.e. a pending `return` (or other abrupt completion) leaving the body
    // must still execute a finally block before the generator can finish.
    private bool HasUnbegunFinally()
    {
        for (var r = Root; r != null; r = r.Parent)
        {
            if (r.Finally > 0 && !r.FinallyBegan)
                return true;
        }

        return false;
    }

    // Unwinds <paramref name="ex"/> through the generator's try-region stack, running
    // catch / finally handlers and popping regions that cannot handle it, until one
    // handles it (a value is produced) or the stack empties (an exception is rethrown;
    // a return completion completes the generator). This is done explicitly here rather
    // than relying on outer GetNext frames to catch a rethrow: on a *direct resume* into
    // a yield suspended inside a try/catch/finally (e.g. Generator.prototype.return
    // parking a return completion there) there is no outer frame, so enclosing `finally`
    // blocks would otherwise be skipped.
    private GeneratorState UnwindException(Exception ex, JSValue lastValue)
    {
        // A handler of this body lies outside every part of a class that shares its frame.
        JSEngine.SetStrictMode(strict);

        while (true)
        {
            var root = Root;
            if (root == null)
            {
                // No region is left to run a finally. A return completion ends the generator
                // with its value (NextCore reads NextJump -1 as done); an exception escapes.
                if (ex is GeneratorReturnCompletion completion)
                    return new GeneratorState(completion.Value ?? JSUndefined.Value, -1, false);

                throw ex;
            }

            // A region whose finally is already running cannot handle a completion raised
            // from within it — pop it and try the enclosing region.
            if (root.FinallyBegan)
            {
                Pop();
                continue;
            }

            // A user `catch` handles a real exception, but NOT a return completion
            // (Generator.prototype.return only runs `finally` blocks and is invisible
            // to user catch clauses), nor one raised inside the catch block itself. Either
            // way the same try statement's `finally` still runs, below.
            if (ex is not GeneratorReturnCompletion && root.Catch > 0 && !root.CatchBegan)
                return GetNext(root.Catch, lastValue, ex);

            if (root.Finally > 0)
            {
                // GetNext(Finally) runs the finally body. If the finally overrides the
                // completion (its own return / yield) it returns a value; otherwise the
                // body's trailing EndFinally(endId) pops this region and resumes `ex`: a
                // return completion comes back as the body's return value, and an exception
                // is re-raised and propagates out (already fully unwound through any inner
                // frames). The pending completion is recorded on the region itself, so a
                // finally nested inside this one can carry its own pending completion without
                // clobbering this one.
                root.PendingError = ex;
                var v = GetNext(root.Finally, lastValue);
                if (v.HasValue)
                    return v;

                throw ex;
            }

            // This region cannot handle `ex` (a return completion with no finally, or a
            // real exception with no finally and no catch that can take it): pop it and
            // unwind at the enclosing region.
            Pop();
        }
    }

    public void PushTry(int @catch, int @finally, int end)
    {
        if (@catch == 0 && @finally == 0)
            throw new ArgumentException("Both catch and finally cannot be empty");

        Root = new TryBlock
        {
            Catch = @catch,
            Finally = @finally,
            End = end,
            Parent = Root
        };
    }


    public void Pop()
    {
        if (Root == null)
            throw new InvalidOperationException();

        Root = Root.Parent;
    }

    // The value of the return completion EndFinally found pending, for TakeReturnValue.
    private JSValue pendingReturnValue;

    /// <summary>
    /// Ends a finally block that completed normally by resuming the completion that entered it.
    /// </summary>
    /// <returns>
    /// 0 when the finally was entered normally: execution continues after the try statement.
    /// 1 for a return completion: the region is popped, and the body then returns
    /// <see cref="TakeReturnValue"/> exactly as a <c>return</c> at this point would, so GetNext
    /// carries it through any enclosing finally without a .NET exception. 1 + n for a pending
    /// jump to the region's target n (see <see cref="LeaveTry"/>): the region is popped and the
    /// body continues the jump. A pending exception is re-thrown.
    /// </returns>
    public int EndFinally(int end)
    {
        PopFinishedRegions(end);
        if (Root == null || Root.End != end)
            return 0;

        var region = Root;
        if (region.PendingError is { } pending)
        {
            Pop();
            if (pending is GeneratorReturnCompletion completion)
            {
                pendingReturnValue = completion.Value ?? JSUndefined.Value;
                return 1;
            }

            throw pending;
        }

        if (region.PendingJump > 0)
        {
            Pop();
            return 1 + region.PendingJump;
        }

        return 0;
    }

    /// <summary>
    /// A break/continue leaving the try or catch block of region <paramref name="end"/>, which
    /// has a finally: the jump waits in the region while the finally runs, and
    /// <see cref="EndFinally"/> resumes it once the finally completes normally. (A finally that
    /// completes abruptly itself overrides the jump, as it would any other completion.)
    /// </summary>
    public void LeaveTry(int end, int jump)
    {
        PopFinishedRegions(end);
        if (Root != null && Root.End == end)
            Root.PendingJump = jump;
    }

    /// <summary>
    /// A break/continue leaving region <paramref name="end"/> with no finally to run first: out
    /// of a try statement without one, or out of the finally block itself, which overrides the
    /// completion that was pending in it.
    /// </summary>
    public void Leave(int end)
    {
        PopFinishedRegions(end);
        if (Root != null && Root.End == end)
            Pop();
    }

    // Regions left without their Pop epilogue whose finally has already run cannot be resumed.
    // Pop them until the region `end` (or one that has not reached its finally) is on top.
    private void PopFinishedRegions(int end)
    {
        while (Root != null && Root.End != end && Root.FinallyBegan)
            Pop();
    }

    public JSValue TakeReturnValue()
    {
        var value = pendingReturnValue;
        pendingReturnValue = null;
        return value;
    }

    public void BeginFinally()
    {
        Root.CatchBegan = false;
        Root.FinallyBegan = true;
    }

    public void BeginCatch() => Root.CatchBegan = true;
}
