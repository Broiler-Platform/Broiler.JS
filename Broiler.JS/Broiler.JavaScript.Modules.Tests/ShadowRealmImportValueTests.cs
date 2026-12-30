using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Broiler.JavaScript.BuiltIns.Number;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Modules;
using Broiler.JavaScript.Runtime;
using Xunit;

namespace Broiler.JavaScript.Modules.Tests;

/// <summary><c>ShadowRealm.prototype.importValue</c>, and <c>import()</c> in the realm of a ShadowRealm.</summary>
public class ShadowRealmImportValueTests
{
    // Reads complete on another thread after a delay, so that a run that does not wait for the other realm loses the import.
    private sealed class MemoryModuleContext(Dictionary<string, string> files) : JSModuleContext
    {
        protected override string Resolve(string dirPath, string relativePath)
            => relativePath == "host" ? relativePath
                : Uri.TryCreate(new Uri(dirPath), relativePath, out var rel) && files.ContainsKey(rel.AbsoluteUri) ? rel.AbsoluteUri : null!;

        protected override string GetModuleDirectory(string fullPath) => fullPath;

        protected override async Task<string> ReadModuleSourceAsync(JSModule module)
        {
            await Task.Delay(20);
            return files[module.filePath];
        }
    }

    private const string Main = "file:///app/main.js";

    private static async Task<string> Run(string main)
    {
        using var ctx = new MemoryModuleContext(new Dictionary<string, string>
        {
            ["file:///app/a.js"] = "import { n } from './b.js'; globalThis.count = (globalThis.count ?? 0) + 1;"
                + "export const x = n; export const f = (g) => g(n) + 1; export const o = {}; export { count as c }; const count = globalThis.count;"
                + "export const same = f instanceof Function;",
            ["file:///app/b.js"] = "export const n = 41;",
            ["file:///app/bad.js"] = "0++;",
            ["file:///app/throws.js"] = "throw 1;",
        });
        ctx.RegisterModule(Storage.KeyStrings.GetOrCreate("host"), new JSObject());
        ctx.Eval("globalThis.log = [];");
        await ctx.RunScriptAsync("const r = new ShadowRealm();" + main, Main, uniqueModuleID: Main);
        return ctx.Eval("log.join()").ToString();
    }

    [Theory]
    [InlineData("'./a.js', 'x'", "41")]
    [InlineData("'./a.js', 'same'", "true")]
    [InlineData("{ toString: () => './a.js' }, 'x'", "41")]
    [InlineData("'./a.js', 'missing'", "TypeError,true")]
    [InlineData("'./a.js', 'toString'", "TypeError,true")]
    [InlineData("'./a.js', 'o'", "TypeError,true")]
    [InlineData("'./bad.js', 'x'", "TypeError,true")]
    [InlineData("'./throws.js', 'x'", "TypeError,true")]
    [InlineData("'./none.js', 'x'", "TypeError,true")]
    [InlineData("'host', 'default'", "TypeError,true")]
    public async Task ImportsOrRejectsWithATypeErrorOfTheCaller(string arguments, string expected)
        => Assert.Equal(expected, await Run(
            $"r.importValue({arguments}).then(v => log.push(v), e => log.push(e.name, Object.getPrototypeOf(e) === TypeError.prototype));"));

    [Theory]
    [InlineData("r.importValue('./a.js', 1)", "TypeError")]
    [InlineData("r.importValue({ toString() { throw new RangeError(); } }, 1)", "RangeError")]
    [InlineData("r.importValue.call({}, './a.js', 'x')", "TypeError")]
    public async Task BadArgumentsThrow(string call, string expected)
        => Assert.Equal(expected, await Run($"try {{ {call}; }} catch (e) {{ log.push(e.name); }}"));

    [Fact]
    public async Task AFunctionIsWrappedBothWays()
        => Assert.Equal("true,83", await Run(
            "const f = await r.importValue('./a.js', 'f'); log.push(Object.getPrototypeOf(f) === Function.prototype, f(n => n * 2));"));

    [Fact]
    public async Task EachRealmHasItsOwnModuleMap()
        => Assert.Equal("1,1,1,1,undefined", await Run(
            "log.push(await r.importValue('./a.js', 'c'), await r.importValue('./a.js', 'c'));"
            + "log.push((await import('./a.js')).c, r.evaluate('count')); delete globalThis.count;"
            + "log.push(String(await new ShadowRealm().importValue('./a.js', 'c').then(() => globalThis.count)));"));

    [Fact]
    public async Task NothingTheOtherRealmReplacesIsCalled()
        => Assert.Equal("41", await Run(
            "r.evaluate('Promise.prototype.then = () => { throw 1; }; 0'); log.push(await r.importValue('./a.js', 'x'));"));

    [Fact]
    public async Task ARunWaitsForWhatTheOtherRealmStarted()
        => Assert.Equal("41,42", await Run(
            "r.evaluate(`(report) => { import('./a.js').then(ns => report(ns.x)); }`)(v => {"
            + " log.push(v); new ShadowRealm().importValue('./a.js', 'f').then(f => log.push(f(() => 41))); });"));

    [Fact]
    public async Task ARealmInsideTheRealmImportsToo()
        => Assert.Equal("41", await Run(
            "r.evaluate(`(report) => { new ShadowRealm().importValue('./a.js', 'x').then(report); }`)(v => { log.push(v); });"));

    [Fact]
    public void APlainRealmRejectsAndDoesNotAskItsLoader()
    {
        using var ctx = new JSContext(experimentalFeatures: JavaScriptFeatureFlags.AllExperimentalEs2026);
        var asked = false;
        ctx.HostImportModule = _ =>
        {
            asked = true;
            return Task.FromResult<JSValue>(new JSNumber(1));
        };
        var name = ctx.Execute("new ShadowRealm().importValue('./a.js', 'x').catch(e => e.name)");
        Assert.Equal("TypeError", name.ToString());
        Assert.False(asked);
    }
}
