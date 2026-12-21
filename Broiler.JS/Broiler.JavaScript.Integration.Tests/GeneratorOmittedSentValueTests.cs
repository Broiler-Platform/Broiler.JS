using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A step that sends no value — iteration, or <c>next()</c> without an argument — resumes the <c>yield</c> a generator is
/// suspended at with <c>undefined</c>, not with what an earlier step sent (ECMA-262 7.4.6, 27.5.1.2 and 27.5.3.3).
/// </summary>
public class GeneratorOmittedSentValueTests
{
    // `g` has received 7 at its first yield and is suspended at its second; `r` records what each yield evaluated to.
    private const string Started =
        "var r = [], g = (function* () { r.push(yield 1); r.push(yield 2); r.push(yield 3); })(); g.next(); g.next(7);";

    private static string Run(string body)
    {
        using var context = new JSContext();
        return context.Eval($"(function () {{ {body} }})()").ToString();
    }

    private static string RunAsync(string body)
    {
        using var context = new JSContext(experimentalFeatures: JavaScriptFeatureFlags.ArrayFromAsync);
        context.Eval("globalThis.result = '<unset>';");
        context.Execute($"(async function () {{ {body} }})().then(v => {{ globalThis.result = v; }}, e => {{ globalThis.result = 'rejected ' + e; }});");
        return context.Eval("'' + globalThis.result").ToString();
    }

    [Theory]
    [InlineData("g.next();", "7,undefined")]
    [InlineData("[...g];", "7,undefined,undefined")]
    [InlineData("Math.max(...g);", "7,undefined,undefined")]
    [InlineData("for (var z of g);", "7,undefined,undefined")]
    [InlineData("for (var z of g) break;", "7,undefined")]
    [InlineData("var [a] = g;", "7,undefined")]
    [InlineData("var [, a] = g;", "7,undefined,undefined")]
    [InlineData("var [...a] = g;", "7,undefined,undefined")]
    [InlineData("var a; [a] = g;", "7,undefined")]
    [InlineData("Array.from(g);", "7,undefined,undefined")]
    [InlineData("new Set(g);", "7,undefined,undefined")]
    [InlineData("[...g.map(x => x)];", "7,undefined,undefined")]
    [InlineData("[...(function* () { yield* g; })()];", "7,undefined,undefined")]
    public void A_Step_That_Sends_Nothing_Resumes_With_Undefined(string step, string expected)
        => Assert.Equal(expected, Run($"{Started} {step} return r.map(String).join();"));

    [Theory]
    // A value that is sent still arrives, undefined and null among them.
    [InlineData("var r = [], g = (function* () { r.push(yield 1); r.push(yield 2); r.push(yield 3); })(); g.next(); g.next(null); g.next(undefined); g.next(4); return r.map(String).join();", "null,undefined,4")]
    [InlineData("var g = (function* () { yield 1; return yield 2; })(); g.next(); g.next(7); return '' + g.next().value;", "undefined")]
    // The completion value of a `yield*` is the value of the expression, and not that of the next yield.
    [InlineData("var r = [], h = (function* () { r.push(yield 0); r.push(yield* (function* () { r.push(yield 1); return 'c'; })()); r.push(yield 2); })(); h.next(); h.next(8); h.next(9); h.next(); return r.map(String).join();", "8,9,c,undefined")]
    [InlineData("var r = [], h = (function* () { r.push(yield 0); r.push(yield* (function* () { })()); r.push(yield* [1]); })(); h.next(); h.next(8); h.next(9); return r.map(String).join();", "8,undefined,undefined")]
    [InlineData("var r = [], h = (function* () { r.push(yield 0); r.push(yield* (function* () { try { yield 1; } catch (e) { return 'c' + e; } })()); r.push(yield 2); })(); h.next(); h.next(5); h.throw('x'); h.next(); return r.map(String).join();", "5,cx,undefined")]
    // Yields reached through throw() and return().
    [InlineData("var r = [], g = (function* () { r.push(yield 1); try { yield 2; } catch (e) { r.push(e, yield 3); } r.push(yield 4); })(); g.next(); g.next(7); g.throw(8); [...g]; return r.map(String).join();", "7,8,undefined,undefined")]
    [InlineData("var r = [], g = (function* () { r.push(yield 1); try { yield 2; } finally { r.push(yield 3); } })(); g.next(); g.next(7); r.push(g.return(8).value); r.push(g.next().value); return r.map(String).join();", "7,3,undefined,8")]
    public void The_Other_Resumptions_Keep_Their_Values(string body, string expected)
        => Assert.Equal(expected, Run(body));

    [Theory]
    // A sync generator iterated by asynchronous code.
    [InlineData(Started + " for await (var z of g);", "7,undefined,undefined")]
    [InlineData(Started + " for await (var z of (async function* () { yield* g; })());", "7,undefined,undefined")]
    [InlineData(Started + " await Array.fromAsync(g);", "7,undefined,undefined")]
    // An async generator.
    [InlineData("var r = [], g = (async function* () { r.push(yield 1); r.push(yield 2); r.push(await 9, yield 3); })(); await g.next(); await g.next(7); await g.next(); for await (var z of g);", "7,undefined,9,undefined")]
    [InlineData("var r = [], g = (async function* () { r.push(yield 0); r.push(yield* (async function* () { r.push(yield 1); return 'c'; })()); r.push(yield 2); })(); await g.next(); await g.next(8); await g.next(9); await g.next();", "8,9,c,undefined")]
    [InlineData("var r = [], g = (async function* () { r.push(yield 1); try { yield 2; } catch (e) { r.push(e, yield 3); } })(); await g.next(); await g.next(7); await g.throw(8); await g.next();", "7,8,undefined")]
    // An await that settles with undefined.
    [InlineData("var r = [await 7, await undefined, await (async () => { })()];", "7,undefined,undefined")]
    public void Asynchronous_Code_Resumes_With_Undefined_Too(string body, string expected)
        => Assert.Equal(expected, RunAsync($"{body} return r.map(String).join();"));
}
