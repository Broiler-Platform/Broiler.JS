#nullable enable
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Broiler.JavaScript.BuiltIns.Symbol;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.BuiltIns.Map;

/// <summary>
/// The entries of a WeakMap: an ephemeron table in which a chain of entries, each value the key of the next, does not make a
/// garbage collection take quadratic time.
/// </summary>
/// <remarks>
/// <para>
/// <see cref="ConditionalWeakTable{TKey,TValue}"/> holds each entry by a dependent handle. The collector finds what such handles
/// keep alive in passes over all of them, until a pass finds nothing new, and .NET gives handles out in an order in which a pass
/// gets about one entry further along a chain built from its head: 4,000 entries take two seconds a collection.
/// </para>
/// <para>
/// So an entry whose value is a key of the same map can refer to that key's entry too (<see cref="Entry.Next"/>), which the
/// collector follows as any other reference. It keeps nothing alive for longer: an entry that is alive keeps its value alive, and
/// the value, as a key, keeps its own entry. For that to hold, an entry is changed in place, and a removed one is emptied.
/// </para>
/// <para>
/// A value that is no key yet needs an empty entry to refer to, which is a handle more, so a map links its entries only once many
/// of its values are keys. <see cref="Inspect"/> decides that each time the map has doubled. A chain through several maps, or
/// through a property of the values, is not linked.
/// </para>
/// </remarks>
internal sealed class WeakMapEntries
{
    /// <summary>The number of entries a map has before it is first looked at; a chain of fewer costs a few milliseconds.</summary>
    internal const int FirstInspection = 256;

    private sealed class Entry
    {
        /// <summary>The value; null where the key has none, which is an entry made only to be referred to, or a removed one.</summary>
        internal JSValue? Value;

        /// <summary>The entry of <see cref="Value"/> as a key of this map, or null.</summary>
        internal Entry? Next;
    }

    private readonly ConditionalWeakTable<JSValue, Entry> table = [];
    private int added;
    private int inspectAt = FirstInspection;

    /// <summary>Whether the entries refer to each other.</summary>
    internal bool IsLinked { get; private set; }

    /// <summary>The value of a key, or null.</summary>
    internal JSValue? Get(JSValue key) => table.TryGetValue(key, out var entry) ? entry.Value : null;

    internal void Set(JSValue key, JSValue value)
    {
        var entry = EntryOf(key);
        entry.Value = value;
        entry.Next = IsLinked ? NextOf(value) : null;
        if (!IsLinked && added >= inspectAt)
            Inspect();
    }

    internal bool Remove(JSValue key)
    {
        if (!table.TryGetValue(key, out var entry))
            return false;

        // Emptied, as the entries whose value is the key may still refer to it.
        var removed = entry.Value != null;
        table.Remove(key);
        entry.Value = null;
        entry.Next = null;
        return removed;
    }

    private Entry EntryOf(JSValue key)
    {
        if (table.TryGetValue(key, out var entry))
            return entry;

        added++;
        return table.GetValue(key, static _ => new Entry());
    }

    private Entry? NextOf(JSValue value) => JSSymbol.CanBeHeldWeakly(value) ? EntryOf(value) : null;

    /// <summary>
    /// Links the entries if at least an eighth of the live ones have a value that is a key, and else waits until the map has twice
    /// as many.
    /// </summary>
    private void Inspect()
    {
        var live = new List<Entry>();
        foreach (var (_, entry) in table)
            live.Add(entry);

        var chained = 0;
        foreach (var entry in live)
        {
            if (entry.Value is { } value && JSSymbol.CanBeHeldWeakly(value) && table.TryGetValue(value, out _))
                chained++;
        }

        added = live.Count;
        if (live.Count < FirstInspection || chained < live.Count / 8)
        {
            inspectAt = System.Math.Max(FirstInspection, live.Count * 2);
            return;
        }

        IsLinked = true;
        foreach (var entry in live)
        {
            if (entry.Value is { } value)
                entry.Next = NextOf(value);
        }
    }
}
