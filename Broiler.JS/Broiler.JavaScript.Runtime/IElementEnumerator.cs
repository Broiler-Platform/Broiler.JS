namespace Broiler.JavaScript.Runtime;

/// <summary>
/// Enumerator protocol for iterating over JavaScript object elements.
/// </summary>
public interface IElementEnumerator
{
    bool MoveNext(out bool hasValue, out JSValue value, out uint index);
    bool MoveNext(out JSValue value);
    bool MoveNextOrDefault(out JSValue value, JSValue @default);
    JSValue NextOrDefault(JSValue @default);

    /// <summary>
    /// One step of <c>for await…of</c>: the result of <c>next()</c>, handed back <em>unexamined</em>
    /// so the async function can await it itself. See <see cref="AsyncIterationStep"/> for why the
    /// awaiting cannot happen here.
    /// </summary>
    /// <remarks>
    /// The default is that of an enumerator with no <c>next()</c>, which an async-from-sync iterator
    /// steps: it synthesises the <c>{value, done}</c> record. <see cref="JSIterator"/>
    /// overrides it to call the iterator's own <c>next()</c>.
    /// </remarks>
    JSValue AsyncNextRaw() =>
        MoveNext(out var value) ? AsyncIterationStep.ValueResult(value) : AsyncIterationStep.DoneResult();
}
