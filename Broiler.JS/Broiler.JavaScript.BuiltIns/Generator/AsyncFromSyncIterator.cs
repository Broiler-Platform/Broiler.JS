using System;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.BuiltIns.Generator;

/// <summary>
/// An async-from-sync iterator (ECMA-262 27.1.6): what <c>for await</c> and an async generator's <c>yield*</c> step where the
/// iterable has no <c>@@asyncIterator</c>. Each step is a promise of the synchronous iterator's result with its value awaited.
/// </summary>
/// <remarks>
/// No script reaches the object, so it is not a JavaScript object. The synchronous iterator is a <see cref="JSIterator"/>, or an
/// enumerator of the engine's own, which has neither <c>return</c> nor <c>throw</c>.
/// </remarks>
internal sealed class AsyncFromSyncIterator(IElementEnumerator sync) : IElementEnumerator, IAsyncDelegateIterator
{
    private readonly IAsyncDelegateIterator iterator = sync as IAsyncDelegateIterator;

    public bool IsAsyncIterator => true;

    // %AsyncFromSyncIteratorPrototype%.next ( [ value ] )

    public JSValue AsyncNextRaw() => Next(sync.AsyncNextRaw);

    public JSValue DelegateNext(JSValue value)
        => Next(iterator == null ? sync.AsyncNextRaw : () => iterator.DelegateNext(value));

    private Promise.JSPromise Next(Func<JSValue> next)
        => Settle(promise => Continue(ResultObject(next(), "next"), promise, closeIterator: true));

    // %AsyncFromSyncIteratorPrototype%.return ( [ value ] )

    public bool TryDelegateReturn(JSValue value, out JSValue result)
    {
        result = Return(value, (out JSValue returned) => iterator.TryDelegateReturn(value, out returned));
        return true;
    }

    public bool TryClose(out JSValue result)
    {
        result = Return(JSUndefined.Value, iterator == null ? null : iterator.TryClose);
        return true;
    }

    private delegate bool Call(out JSValue result);

    private Promise.JSPromise Return(JSValue value, Call call)
        => Settle(promise =>
        {
            if (iterator == null || !call(out var result))
                promise.Resolve(AsyncIterationStep.Record(value ?? JSUndefined.Value, done: true));
            else
                Continue(ResultObject(result, "return"), promise, closeIterator: false);
        });

    // %AsyncFromSyncIteratorPrototype%.throw ( [ value ] )

    public bool TryDelegateThrow(JSValue value, out JSValue result)
    {
        result = Settle(promise =>
        {
            if (iterator != null && iterator.TryDelegateThrow(value, out var thrown))
            {
                Continue(ResultObject(thrown, "throw"), promise, closeIterator: true);
                return;
            }

            // The iterator gets the chance to clean up, and its error wins over the protocol's.
            if (iterator != null && iterator.TryClose(out var closed))
                ResultObject(closed, "return");

            throw JSEngine.NewTypeError("Iterator does not provide a throw method");
        });
        return true;
    }

    // AsyncFromSyncIteratorContinuation
    private void Continue(JSValue result, Promise.JSPromise promise, bool closeIterator)
    {
        var done = result[KeyStrings.done].BooleanValue;
        JSGenerator.Await(result[KeyStrings.value],
            value => promise.Resolve(AsyncIterationStep.Record(value, done)),
            error =>
            {
                if (!done && closeIterator)
                    CloseAfterThrow();

                promise.Reject(error);
            });
    }

    // IteratorClose of a throw completion, over which an error of return() does not win.
    private void CloseAfterThrow()
    {
        try
        {
            iterator?.TryClose(out _);
        }
        catch (Exception)
        {
        }
    }

    private static JSValue ResultObject(JSValue result, string method)
        => result.IsObject ? result : throw JSEngine.NewTypeError($"Iterator {method} result is not an object");

    // The step's promise, which an error of `step` rejects.
    private static Promise.JSPromise Settle(Action<Promise.JSPromise> step)
    {
        var promise = new Promise.JSPromise(static (_, _) => { });
        try
        {
            step(promise);
        }
        catch (Exception ex)
        {
            promise.Reject(JSException.ErrorFrom(ex));
        }

        return promise;
    }

    // The members of a synchronous enumerator: neither user of this type steps it so.

    public bool MoveNext(out bool hasValue, out JSValue value, out uint index) => throw new NotSupportedException();

    public bool MoveNext(out JSValue value) => throw new NotSupportedException();

    public bool MoveNextOrDefault(out JSValue value, JSValue @default) => throw new NotSupportedException();

    public JSValue NextOrDefault(JSValue @default) => throw new NotSupportedException();
}
