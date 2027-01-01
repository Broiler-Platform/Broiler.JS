using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Broiler.JavaScript.BuiltIns.Map;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.BuiltIns.Tests;

/// <summary>
/// A WeakMap whose values are its keys too, which links its entries (<see cref="WeakMapEntries"/>): it answers as any other map,
/// a collection takes no quadratic time over it, and the links keep nothing alive that the map would not.
/// </summary>
public class WeakMapEntriesTests
{
    private const int Many = 4 * WeakMapEntries.FirstInspection;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void A_chain_is_linked_and_survives_by_its_head_in_either_order(bool fromTheTail)
    {
        using var context = new JSContext();
        var entries = new WeakMapEntries();
        var head = MakeChain(entries, Many, fromTheTail);
        Assert.True(entries.IsLinked);
        Collect();
        Assert.Equal(Many, Length(entries, head));
        GC.KeepAlive(head);
    }

    [Fact]
    public void A_collection_takes_no_quadratic_time_over_a_chain()
    {
        // 50,000 entries: quadratic time predicts minutes, and linked they take some milliseconds.
        using var context = new JSContext();
        var entries = new WeakMapEntries();
        var head = MakeChain(entries, 50_000, fromTheTail: false);
        var clock = Stopwatch.StartNew();
        GC.Collect();
        Assert.True(clock.Elapsed < TimeSpan.FromSeconds(10), $"a collection took {clock.Elapsed}");
        Assert.Equal(50_000, Length(entries, head));
    }

    [Fact]
    public void Values_that_are_no_keys_leave_a_map_unlinked()
    {
        using var context = new JSContext();
        var entries = new WeakMapEntries();
        var keys = new List<JSObject>();
        for (var i = 0; i < Many; i++)
        {
            keys.Add(new JSObject());
            entries.Set(keys[i], new JSObject());
        }

        Assert.False(entries.IsLinked);

        // A chain that the map gets later is found when it has doubled.
        var head = MakeChain(entries, 2 * Many, fromTheTail: false);
        Assert.True(entries.IsLinked);
        Assert.Equal(2 * Many, Length(entries, head));
        Assert.NotNull(entries.Get(keys[0]));
    }

    [Fact]
    public void A_value_that_only_has_an_entry_to_be_referred_to_is_no_key()
    {
        using var context = new JSContext();
        var entries = new WeakMapEntries();
        var head = MakeChain(entries, Many, fromTheTail: false);
        var value = new JSObject();
        entries.Set(head, value);
        Assert.Null(entries.Get(value));
        Assert.False(entries.Remove(value));
        entries.Set(value, head);
        Assert.Same(head, entries.Get(value));
        Assert.True(entries.Remove(value));
        Assert.False(entries.Remove(value));
        Assert.Null(entries.Get(value));
        Assert.Same(value, entries.Get(head));
    }

    [Fact]
    public void A_linked_chain_is_collected_with_its_head()
    {
        using var context = new JSContext();
        var entries = new WeakMapEntries();
        var (first, last) = DroppedChain(entries);
        Assert.True(entries.IsLinked);
        AssertCollected(first);
        AssertCollected(last);
        GC.KeepAlive(entries);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void The_rest_of_a_chain_is_collected_once_an_entry_is_removed_or_changed(bool remove)
    {
        using var context = new JSContext();
        var entries = new WeakMapEntries();
        var head = MakeChain(entries, Many, fromTheTail: false);
        var (kept, rest) = Cut(entries, head, remove);
        AssertCollected(rest);
        Assert.Same(kept, entries.Get(head));
        GC.KeepAlive(entries);
    }

    [Fact]
    public void The_values_of_a_dead_map_are_collected_while_their_keys_live()
    {
        using var context = new JSContext();
        var head = new JSObject();
        AssertCollected(FillAndDropMap(head));
        GC.KeepAlive(head);
    }

    private static JSObject MakeChain(WeakMapEntries entries, int count, bool fromTheTail)
    {
        var current = new JSObject();
        var head = current;
        for (var i = 0; i < count; i++)
        {
            var other = new JSObject();
            if (fromTheTail)
                entries.Set(other, current);
            else
                entries.Set(current, other);
            current = other;
        }

        return fromTheTail ? current : head;
    }

    private static int Length(WeakMapEntries entries, JSValue head)
    {
        var length = 0;
        for (var value = entries.Get(head); value != null; value = entries.Get(value))
            length++;
        return length;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (WeakReference First, WeakReference Last) DroppedChain(WeakMapEntries entries)
    {
        var head = MakeChain(entries, Many, fromTheTail: false);
        JSValue last = head;
        while (entries.Get(last) is { } next)
            last = next;
        return (new WeakReference(head), new WeakReference(last));
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static (JSValue Kept, WeakReference Third) Cut(WeakMapEntries entries, JSValue head, bool remove)
    {
        var second = entries.Get(head);
        var rest = new WeakReference(entries.Get(second));
        if (remove)
            Assert.True(entries.Remove(second));
        else
            entries.Set(second, JSUndefined.Value);
        return (second, rest);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference FillAndDropMap(JSObject head)
    {
        var entries = new WeakMapEntries();
        JSValue current = head;
        for (var i = 0; i < Many; i++)
        {
            var next = new JSObject();
            entries.Set(current, next);
            current = next;
        }

        Assert.True(entries.IsLinked);
        return new WeakReference(entries.Get(head));
    }

    private static void AssertCollected(WeakReference reference)
    {
        for (var i = 0; i < 8 && reference.IsAlive; i++)
            Collect();
        Assert.False(reference.IsAlive);
    }

    private static void Collect()
    {
        GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true, compacting: true);
        GC.WaitForPendingFinalizers();
    }
}
