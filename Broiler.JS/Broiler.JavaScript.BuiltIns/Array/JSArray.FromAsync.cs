using System;
using Broiler.JavaScript.BuiltIns.Function;
using Broiler.JavaScript.BuiltIns.Generator;
using Broiler.JavaScript.BuiltIns.Number;
using Broiler.JavaScript.BuiltIns.Promise;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Engine.Core;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.BuiltIns.Array;

public partial class JSArray
{
    /// <summary>
    /// Array.fromAsync ( asyncItems [ , mapper [ , thisArg ] ] ): a promise of an array of the values of an async iterable, an
    /// iterable or an array-like object, each awaited. An error of any step rejects the promise.
    /// </summary>
    [JSExport("fromAsync", Length = 1, Feature = (int)JavaScriptFeatureFlags.ArrayFromAsync)]
    public static JSValue StaticFromAsync(in Arguments a)
    {
        var (items, mapper, thisArg) = a.Get3();
        return new FromAsync(a.This, mapper, thisArg).Start(items);
    }

    /// <summary>
    /// The body of Array.fromAsync, an async function of the specification: each of its awaits ends a method here, and what follows
    /// it is the next one, run in the promise's job.
    /// </summary>
    private sealed class FromAsync(JSValue constructor, JSValue mapper, JSValue thisArg)
    {
        private readonly JSPromise promise = new(static (_, _) => { });
        private readonly bool mapping = !mapper.IsUndefined;
        private IAsyncDelegateIterator iterator;
        private JSObject arrayLike;
        private JSObject result;
        private long length;
        private long index;

        public JSPromise Start(JSValue items)
        {
            Run(() =>
            {
                if (mapping && !mapper.IsFunction)
                    throw JSEngine.NewTypeError("Array.fromAsync: mapper must be a function");

                if (items.IsNullOrUndefined)
                    throw JSEngine.NewTypeError(JSException.Cannot_convert_undefined_or_null_to_object);

                var asyncMethod = Method(items, SymbolAsyncIterator);
                var syncMethod = asyncMethod == null ? Method(items, SymbolIterator) : null;
                if (asyncMethod == null && syncMethod == null)
                {
                    arrayLike = ToArrayLikeObject(items);
                    length = GetArrayLikeLengthLong(arrayLike);
                    result = Construct(new JSNumber(length)) ?? ArrayCreateChecked(length);
                    NextElement();
                    return;
                }

                var iterated = (asyncMethod ?? syncMethod).InvokeFunction(new Arguments(items));
                if (!iterated.IsObject)
                    throw JSEngine.NewTypeError("The iterator is not an object");

                iterator = asyncMethod != null
                    ? new JSIterator(iterated, awaitResult: true)
                    : new AsyncFromSyncIterator(new JSIterator(iterated));
                result = Construct(null) ?? new JSArray();
                NextStep();
            });
            return promise;
        }

        // GetMethod(value, key), null where there is none.
        private static JSValue Method(JSValue value, IJSSymbol key)
        {
            var method = value.PropertyOrUndefined(key);
            if (method.IsNullOrUndefined)
                return null;

            return method.IsFunction ? method : throw JSEngine.NewTypeError($"{key} is not a function");
        }

        // Construct(C, « argument »), null where C is no constructor.
        private JSObject Construct(JSValue argument)
        {
            if (!JSConstructorOperations.IsConstructor(constructor))
                return null;

            return constructor.CreateInstance(argument == null ? new Arguments(JSUndefined.Value) : new Arguments(JSUndefined.Value, argument)) as JSObject
                ?? throw JSEngine.NewTypeError("Array.fromAsync constructor must return an object");
        }

        // An iterator's values.

        private void NextStep() => Await(((IElementEnumerator)iterator).AsyncNextRaw(), step =>
        {
            if (AsyncIterationStep.IsDone(step))
            {
                Finish();
                return;
            }

            var value = AsyncIterationStep.Value(step);
            Closing(() =>
            {
                if (mapping)
                    JSGenerator.Await(Map(value), mapped => Closing(() => Store(mapped)), Close);
                else
                    Store(value);
            });

            void Store(JSValue item)
            {
                CreateDataPropertyOrThrow(result, checked((uint)index), item);
                index++;
                Run(NextStep);
            }
        });

        // AsyncIteratorClose of a throw completion, over which neither an error nor a rejection of return() wins.
        private void Close(JSValue error)
        {
            JSValue closed = null;
            try
            {
                iterator.TryClose(out closed);
            }
            catch (Exception)
            {
            }

            if (closed == null)
                promise.Reject(error);
            else
                JSGenerator.Await(closed, _ => promise.Reject(error), _ => promise.Reject(error));
        }

        private void Closing(Action step)
        {
            try
            {
                step();
            }
            catch (Exception ex)
            {
                Close(JSException.ErrorFrom(ex));
            }
        }

        // An array-like object's elements.

        private void NextElement()
        {
            if (index == length)
            {
                Finish();
                return;
            }

            // Array.from's limit: no index past it is an array index.
            var key = checked((uint)index);
            Await(arrayLike[key], value =>
            {
                if (mapping)
                    Await(Map(value), Store);
                else
                    Store(value);
            });

            void Store(JSValue item)
            {
                CreateDataPropertyOrThrow(result, key, item);
                index++;
                NextElement();
            }
        }

        private JSValue Map(JSValue value) => mapper.InvokeFunction(new Arguments(thisArg, value, new JSNumber(index)));

        private void Finish()
        {
            result.SetPropertyOrThrow(KeyStrings.length.ToJSValue(), new JSNumber(index));
            promise.Resolve(result);
        }

        private void Await(JSValue value, Action<JSValue> next)
            => JSGenerator.Await(value, settled => Run(() => next(settled)), promise.Reject);

        private void Run(Action step)
        {
            try
            {
                step();
            }
            catch (Exception ex)
            {
                promise.Reject(JSException.ErrorFrom(ex));
            }
        }
    }
}
