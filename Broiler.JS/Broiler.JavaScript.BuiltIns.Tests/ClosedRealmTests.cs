using System.Runtime.CompilerServices;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.BuiltIns.Tests;

/// <summary>
/// A realm goes when it is closed, and all that it had with it. What the process keeps for longer than a realm — the inline
/// caches of the property sites, the symbols, the small numbers and every static table — must therefore refer to nothing
/// that belongs to one. Each script here left its realm in memory for as long as the process ran.
/// </summary>
public class ClosedRealmTests
{
    private const int Realms = 12;

    [Theory]
    // The inline caches: a property created, one read off a prototype, and one read further up.
    [InlineData("var o = {}; o.a = 1;")]
    [InlineData("function F() {} F.prototype.m = function () { return 1; }; var f = new F(); f.x = 1; f.m(); f.m();")]
    [InlineData("class A { m() { return 1; } } class B extends A { constructor() { super(); this.x = 1; } } new B().m();")]
    // The prototypes of the iterators.
    [InlineData("for (var x of [1, 2]) {}")]
    [InlineData("var [a, b] = [1, 2];")]
    [InlineData("new Map([[1, 2]]).keys().next();")]
    [InlineData("new Set([1]).values().next();")]
    [InlineData("'ab'[Symbol.iterator]().next();")]
    [InlineData("'aXb'.matchAll(/X/g).next();")]
    // The strings of a tagged template.
    [InlineData("(function (strings) { return strings.raw[0]; })`a${1}b`;")]
    // The values that all realms share. Each realm uses a number of its own.
    [InlineData("Symbol('a').description;")]
    [InlineData("(REALM).toFixed(1);")]
    [InlineData("(REALM).constructor;")]
    [InlineData("(REALM)[Symbol.toPrimitive];")]
    [InlineData("var k = 'x'; (REALM)[k] = 1;")]
    public void AClosedRealmIsLetGo(string script)
    {
        var closed = Enumerable.Range(0, Realms).Select(i => OpenAndClose(script.Replace("REALM", (100 + i).ToString()))).ToArray();

        for (var i = 0; i < 4; i++)
        {
            GC.Collect(GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
            GC.WaitForPendingFinalizers();
        }

        // The last ones may still be referred to from a stack or a pool.
        Assert.InRange(closed.Count(static realm => realm.IsAlive), 0, Realms / 3);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    private static WeakReference OpenAndClose(string script)
    {
        using var realm = new JSContext();
        realm.Eval(script);
        return new WeakReference(realm);
    }

    /// <summary>The iterators of one kind have one prototype in a realm (§23.1.5.2, §22.2.9.2), and another one in the next.</summary>
    [Fact]
    public void EachRealmHasAPrototypeForEachKindOfIterator()
    {
        const string script = """
            function kinds() { return [[1].values(), new Map([[1, 2]]).keys(), new Set([1]).values(), 'a'[Symbol.iterator](), 'a'.matchAll(/a/g)].map(Object.getPrototypeOf); }
            var first = kinds(), again = kinds();
            [first.map(function (p) { return p[Symbol.toStringTag]; }).join(), first.every(function (p, i) { return p === again[i]; }), new Set(first).size,
             first.every(function (p) { return Object.getPrototypeOf(p) === Iterator.prototype; }), Object.getPrototypeOf([].entries()) === first[0]].join('|');
            """;
        using var one = new JSContext();
        using var other = new JSContext();

        foreach (var realm in new[] { one, other })
            Assert.Equal("Array Iterator,Map Iterator,Set Iterator,String Iterator,RegExp String Iterator|true|5|true|true", realm.Eval(script).ToString());
        for (var i = 0; i < 5; i++)
            Assert.NotSame(one.Eval($"first[{i}]"), other.Eval($"first[{i}]"));
    }

    /// <summary>
    /// GetTemplateObject (§13.2.8.4) has a map for each realm. Realms that share compiled code got the array of the first.
    /// </summary>
    [Fact]
    public void ATemplateObjectBelongsToTheRealmThatItIsUsedIn()
    {
        const string script = "function tag(strings) { return strings; } function site() { return tag`a${1}b`; }" +
            "[site() instanceof Array, site() === site(), site().raw instanceof Array, Object.isFrozen(site()), site().join()].join();";
        var code = new DictionaryCodeCache(new DictionaryCodeCacheOptions());

        for (var i = 0; i < 3; i++)
        {
            using var realm = new JSContext { CodeCache = code };
            Assert.Equal("true,true,true,true,a,b", realm.Eval(script).ToString());
        }
    }
}
