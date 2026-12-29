using System.Runtime.CompilerServices;
using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.BuiltIns.Tests;

// for await and an async generator's yield* over an iterable without @@asyncIterator step an async-from-sync iterator (ECMA-262
// 27.1.6), and those over an async generator call the methods it has. The logs are Node 22's, but where an iterator is closed for
// a rejected value or a missing throw(): the specification closes it since, and test262's AsyncFromSyncIteratorPrototype asks for it.
public class AsyncFromSyncIteratorTests
{
    // it(n, {v, ret, thr}): an iterable of n values that logs each call as its name, its number of arguments and the arguments.
    private const string Helpers = """
        var log = [];
        const it = (n, o = {}) => ({ [Symbol.iterator]() {
            let i = 0;
            const r = { next(...a) { log.push('n' + a.length + a); return i < n ? { done: false, value: o.v ? o.v(i++) : i++ } : { done: true, value: 'end' }; } };
            if (o.ret) r.return = (...a) => { log.push('r' + a.length + a); return o.ret(...a); };
            if (o.thr) r.throw = (...a) => { log.push('t' + a.length + a); return o.thr(...a); };
            return r;
        } });
        const name = e => String(e && e.name || e);
        const step = async (g, k, v) => { try { const r = await g[k](v); log.push(r.value + (r.done ? '.' : '')); } catch (e) { log.push('E' + name(e)); } };
        const ticks = n => { let p = Promise.resolve(); for (let i = 1; i <= n; i++) p = p.then(() => log.push('T' + i)); };
        """;

    private static string Run(string body)
    {
        RuntimeHelpers.RunClassConstructor(typeof(Clr.DefaultClrInterop).TypeHandle);
        using var context = new JSContext(experimentalFeatures: JavaScriptFeatureFlags.AllExperimentalEs2026);
        context.Eval(Helpers + "(async () => { " + body + " })().catch(e => log.push('U' + name(e)));");
        return context.Eval("log.join(' ')").ToString();
    }

    [Theory]
    [InlineData("ticks(9); for await (const x of [Promise.resolve(1), 2]) log.push(x); log.push('post');", "T1 T2 1 T3 T4 2 T5 T6 post T7 T8 T9")]
    [InlineData("ticks(4); for await (const x of []) ; log.push('post');", "T1 T2 post T3 T4")]
    [InlineData("for await (const x of it(2)) log.push(x);", "n0 0 n0 1 n0")]
    [InlineData("for await (const x of 'a\\u{1F600}') log.push(x.length);", "1 2")]
    [InlineData("for await (const x of { [Symbol.asyncIterator]: null, [Symbol.iterator]: () => [5].values() }) log.push(x);", "5")]
    [InlineData("for await (const x of 5) ;", "UTypeError")]
    public void ForAwait(string body, string expected) => Assert.Equal(expected, Run(body));

    [Theory]
    [InlineData("for await (const x of it(3, { ret: () => ({}) })) break;", "n0 r0")]
    [InlineData("for await (const x of it(3, { ret: () => 1 })) break;", "n0 r0 UTypeError")]
    [InlineData("for await (const x of it(3, { ret: () => { throw 'R'; } })) throw 'B';", "n0 r0 UB")]
    [InlineData("for await (const x of it(3, { v: () => Promise.reject('J'), ret: () => ({}) })) ;", "n0 r0 UJ")]
    [InlineData("for await (const x of it(3, { v: () => Promise.reject('J'), ret: () => { throw 'R'; } })) ;", "n0 r0 UJ")]
    [InlineData("for await (const x of it(3, { v: () => Promise.reject('J') })) ;", "n0 UJ")]
    public void ForAwaitCloses(string body, string expected) => Assert.Equal(expected, Run(body));

    [Theory]
    [InlineData("async function* h() { log.push(yield* it(1)); } const o = h(); await step(o, 'next', 'a'); await step(o, 'next', 'b'); ", "n1 0 n1b end undefined.")]
    [InlineData("async function* h() { yield* it(3, { ret: v => ({ value: Promise.resolve(v + '!'), done: true }) }); } const o = h(); await step(o, 'next'); await step(o, 'return', 'q');", "n1 0 r1q q!.")]
    [InlineData("async function* h() { yield* it(3); } const o = h(); await step(o, 'next'); await step(o, 'return', 'q');", "n1 0 q.")]
    [InlineData("async function* h() { yield* it(3, { thr: v => ({ value: Promise.resolve(v + '!'), done: false }) }); } const o = h(); await step(o, 'next'); await step(o, 'throw', 'q'); await step(o, 'next', 'b');", "n1 0 t1q q! n1b 1")]
    [InlineData("async function* h() { yield* it(3, { ret: () => ({}) }); } const o = h(); await step(o, 'next'); await step(o, 'throw', 'q');", "n1 0 r0 ETypeError")]
    [InlineData("async function* h() { yield* it(3, { ret: () => { throw 'R'; } }); } const o = h(); await step(o, 'next'); await step(o, 'throw', 'q');", "n1 0 r0 ER")]
    [InlineData("async function* h() { yield* it(3, { v: () => Promise.reject('J') }); } const o = h(); await step(o, 'next');", "n1 EJ")]
    public void YieldStar(string body, string expected) => Assert.Equal(expected, Run(body));

    // Array.fromAsync awaits its input, where it stepped an async generator synchronously and resumed its awaits with undefined.
    [Theory]
    [InlineData("async function* g() { yield await 1; yield* [2, Promise.resolve(3)]; } log.push(await Array.fromAsync(g()));", "1,2,3")]
    [InlineData("log.push(await Array.fromAsync(it(2, { v: i => Promise.resolve(i * 2) }), async (x, i) => x + ':' + i));", "n0 n0 n0 0:0,2:1")]
    [InlineData("log.push(await Array.fromAsync({ length: 3, 0: 1, 1: Promise.resolve(2) }, x => x));", "1,2,")]
    [InlineData("await Array.fromAsync(it(3, { ret: () => ({}) }), async () => { throw 'M'; });", "n0 r0 UM")]
    [InlineData("await Array.fromAsync({ length: 1, 0: Promise.reject('J') });", "UJ")]
    [InlineData("const p = Array.fromAsync(null); log.push('returned'); await p;", "returned UTypeError")]
    [InlineData("class C { constructor(...a) { log.push('C' + a); } } const c = await Array.fromAsync.call(C, [7]); log.push(c instanceof C, c[0], c.length);", "C true 7 1")]
    public void ArrayFromAsync(string body, string expected) => Assert.Equal(expected, Run(body));

    // The methods of an async generator are looked up, as those of any async iterator.
    [Theory]
    [InlineData("P.next = function (...a) { log.push('N' + a.length); return next.apply(this, a); }; for await (const x of g()) log.push(x);", "N0 1 N0 2 N0 fin")]
    [InlineData("const o = g(); o.return = (...a) => { log.push('own' + a.length); return {}; }; for await (const x of o) break;", "own0")]
    [InlineData("for await (const x of g()) break;", "fin")]
    [InlineData("g.prototype[Symbol.asyncIterator] = () => [7].values(); for await (const x of g()) log.push(x);", "7")]
    [InlineData("const o = g(); o[Symbol.asyncIterator] = () => { log.push('AI'); return o; }; for await (const x of o) log.push(x);", "AI 1 2 fin")]
    public void AsyncGenerator(string body, string expected)
        => Assert.Equal(expected, Run("async function* g() { try { yield 1; yield 2; } finally { log.push('fin'); } } const P = Object.getPrototypeOf(g.prototype), next = P.next; " + body));
}
