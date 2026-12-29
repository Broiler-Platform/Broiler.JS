using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Broiler.JavaScript.Modules;
using Xunit;

namespace Broiler.JavaScript.Modules.Tests;

// The import defer proposal: a module imported in the defer phase is loaded and linked with the graph, but evaluated when its
// namespace is first asked about a string key. test262's import-defer tests cover each internal method; these add the module
// kinds, eval code and failures those leave out.
public class ImportDeferTests
{
    private sealed class MemoryModuleContext(Dictionary<string, string> files) : JSModuleContext
    {
        protected override string Resolve(string dirPath, string relativePath)
            => Uri.TryCreate(new Uri(dirPath), relativePath, out var rel) ? rel.AbsoluteUri : null!;

        protected override string GetModuleDirectory(string fullPath) => fullPath;

        protected override Task<string> ReadModuleSourceAsync(JSModule module)
            => Task.FromResult(files.TryGetValue(module.filePath, out var source) ? source : throw new FileNotFoundException(module.filePath));
    }

    private const string Main = "file:///app/main.js";

    /// <summary>Runs <paramref name="main"/>, whose modules push to <c>log</c>, and returns the log.</summary>
    private static async Task<string> Run(string main, params (string Name, string Source)[] modules)
    {
        var files = new Dictionary<string, string> { [Main] = main };
        foreach (var (name, source) in modules)
            files["file:///app/" + name] = source;

        using var ctx = new MemoryModuleContext(files);
        ctx.Eval("globalThis.log = [];");
        await ctx.RunScriptAsync(main, Main, uniqueModuleID: Main);
        return ctx.Eval("log.join()").ToString();
    }

    private static readonly (string, string) A = ("a.js", "log.push('a'); export let x = 1; export function then() {}");

    [Theory]
    [InlineData("ns.x", "before,a,1")]
    [InlineData("'x' in ns", "before,a,true")]
    [InlineData("ns.missing", "before,a,undefined")]
    [InlineData("Object.keys(ns)", "before,a,x")]
    [InlineData("ns.then", "before,undefined")]
    [InlineData("'then' in ns", "before,false")]
    [InlineData("ns[Symbol.toStringTag]", "before,Deferred Module")]
    [InlineData("Reflect.set(ns, 'x', 2)", "before,false")]
    [InlineData("typeof ns", "before,object")]
    [InlineData("eval('var x = 5; ns.x')", "before,a,1")]
    [InlineData("eval('let log = []; ns.x')", "before,a,1")]
    public async Task FirstUseEvaluates(string use, string expected)
        => Assert.Equal(expected, await Run($"import defer * as ns from './a.js'; log.push('before'); log.push(String({use}));", A));

    [Fact]
    public async Task DependenciesAreDeferredToo()
        => Assert.Equal("main,c,b,1", await Run("import defer * as ns from './b.js'; log.push('main'); log.push(ns.y);",
            ("b.js", "import { z } from './c.js'; log.push('b'); export const y = z;"), ("c.js", "log.push('c'); export const z = 1;")));

    [Fact]
    public async Task DependencyThatAwaitsIsEvaluatedFirst()
        => Assert.Equal("c,main,b,1", await Run("import defer * as ns from './b.js'; log.push('main'); log.push(ns.y);",
            ("b.js", "import { z } from './c.js'; log.push('b'); export const y = z;"), ("c.js", "await 0; log.push('c'); export const z = 1;")));

    // JSON has nothing to evaluate, and a CommonJS module's body is its evaluation.
    [Theory]
    [InlineData("d.cjs", "log.push('cjs'); module.exports = 7;", "main,cjs,7")]
    [InlineData("d.json", "7", "main,7")]
    public async Task OtherKindsOfModule(string name, string source, string expected)
        => Assert.Equal(expected, await Run($"import defer * as ns from './{name}'; log.push('main'); log.push(ns.default);", (name, source)));

    [Fact]
    public async Task EagerImportOfTheSameModuleEvaluatesIt()
        => Assert.Equal("a,main,false,1", await Run("import defer * as ns from './a.js'; import * as eager from './a.js'; log.push('main', ns === eager, ns.x);", A));

    [Fact]
    public async Task ReExportedNamespacesOfTheTwoPhasesAreAmbiguous()
        => Assert.Equal("SyntaxError", await Run("await import('./all.js').then(ns => log.push('n' in ns)); try { await import('./named.js'); } catch (e) { log.length = 0; log.push(e.name); }",
            ("all.js", "export * from './p.js'; export * from './q.js';"), ("named.js", "import { n } from './all.js';"),
            ("p.js", "import defer * as n from './a.js'; export { n };"), ("q.js", "import * as n from './a.js'; export { n };"), A));

    [Theory]
    [InlineData("try { ns.x } catch (e) { log.push(e) } try { ns.y } catch (e) { log.push(e) }", "bad,1,1")]
    [InlineData("await import('./bad.js').catch(e => log.push(e)); try { ns.x } catch (e) { log.push(e) }", "bad,1,1")]
    public async Task ErrorIsThrownAtEachUse(string main, string expected)
        => Assert.Equal(expected, await Run("import defer * as ns from './bad.js';" + main, ("bad.js", "log.push('bad'); export let x; throw 1;")));

    [Fact]
    public async Task ModuleThatIsBeingEvaluatedIsATypeError()
        => Assert.Equal("TypeError,1", await Run("import defer * as ns from './self.js'; log.push(ns.x);",
            ("self.js", "import defer * as me from './self.js'; try { me.x } catch (e) { log.push(e.name) } export let x = 1;")));

    [Theory]
    [InlineData("const ns = await import.defer('./a.js'); log.push('main'); log.push(ns.x);", "main,a,1")]
    [InlineData("const ns = await (0, eval)(\"import.defer('./a.js')\"); log.push('main'); log.push(ns.x);", "main,a,1")]
    [InlineData("const ns = await import('./plain.js', undefined); log.push('main'); log.push(ns.x);", "plain,main,1")]
    [InlineData("const ns = await import.defer('./a.js', { with: {} }); log.push('main'); log.push(ns.x);", "main,a,1")]
    [InlineData("const ns = await import.defer('./j.json', { with: { type: 'json' } },); log.push(ns.default);", "7")]
    [InlineData("await import.defer('./a.js', { with: { type: 'json' } }).catch(e => log.push(e.name));", "TypeError")]
    [InlineData("await import.defer('./a.js', 1).catch(e => log.push(e.name));", "TypeError")]
    [InlineData("import.defer('./none.js').catch(e => log.push('refused'));", "refused")]
    [InlineData("await import.defer('./waits.js').catch(e => log.push('refused ' + e));", "refused 2")]
    [InlineData("import defer * as s from './a.js'; log.push(s === await import.defer('./a.js'));", "true")]
    public async Task DynamicImport(string main, string expected)
        => Assert.Equal(expected, await Run(main, A, ("j.json", "7"), ("plain.js", "log.push('plain'); export let x = 1;"), ("waits.js", "import './rejects.js'; log.push('no');"), ("rejects.js", "await 0; throw 2;")));

    [Theory]
    [InlineData("import defer { x } from './a.js';")]
    [InlineData("import defer d from './a.js';")]
    [InlineData("export defer * as ns from './a.js';")]
    public async Task OnlyANamespaceIsDeferred(string main)
        => await Assert.ThrowsAnyAsync<Exception>(() => Run(main, A));

    [Fact]
    public async Task DeferIsStillAName()
        => Assert.Equal("a,1", await Run("import defer from './b.js'; log.push(defer);", ("b.js", "import { x } from './a.js'; export default x;"), A));
}
