using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Modules;
using Broiler.JavaScript.Runtime;
using Xunit;

namespace Broiler.JavaScript.Modules.Tests;

/// <summary>
/// The source phase imports proposal: a module imported in the source phase is loaded and gives its source object, which no
/// kind of module here has, so that the import is a SyntaxError and nothing evaluates.
/// </summary>
public class ImportSourceTests
{
    private sealed class MemoryModuleContext(Dictionary<string, string> files) : JSModuleContext
    {
        public readonly List<string> Read = [];

        protected override string Resolve(string dirPath, string relativePath)
            => Uri.TryCreate(new Uri(dirPath), relativePath, out var rel) && files.ContainsKey(rel.AbsoluteUri) ? rel.AbsoluteUri : null!;

        protected override string GetModuleDirectory(string fullPath) => fullPath;

        protected override Task<string> ReadModuleSourceAsync(JSModule module)
        {
            Read.Add(Path.GetFileName(module.filePath));
            return Task.FromResult(files[module.filePath]);
        }
    }

    private const string Main = "file:///app/main.js";

    /// <summary>Runs <paramref name="main"/> and returns what the modules pushed to <c>log</c>, then the modules read.</summary>
    private static async Task<string> Run(string main)
    {
        using var ctx = new MemoryModuleContext(new Dictionary<string, string>
        {
            ["file:///app/a.js"] = "import './b.js'; log.push('a'); export default 1;",
            ["file:///app/b.js"] = "log.push('b');",
            ["file:///app/bad.js"] = "0++;",
            ["file:///app/d.json"] = "7",
            ["file:///app/c.cjs"] = "log.push('c');",
            ["file:///app/static.js"] = "import './b.js'; import source x from './a.js'; log.push('static');",
            ["file:///app/both.js"] = "import source x from './a.js'; import y from './a.js'; log.push('both');",
            ["file:///app/reexport.js"] = "import source x from './a.js'; export { x };",
            ["file:///app/lost.js"] = "import source x from './none.js';",
            ["file:///app/names.js"] = "import source from './a.js'; log.push(source); export {};",
        });
        ctx.Eval("globalThis.log = [];");
        await ctx.RunScriptAsync(main, Main, uniqueModuleID: Main);
        return ctx.Eval("log.join()") + "|" + string.Join(",", ctx.Read);
    }

    private static string Report(string call) => $"await {call}.then(() => log.push('fulfilled'), e => log.push(e.name));";

    [Theory]
    [InlineData("import.source('./a.js')", "SyntaxError|a.js")]
    [InlineData("import.source({ toString: () => './a.js' })", "SyntaxError|a.js")]
    [InlineData("import.source({ toString() { throw new RangeError(); } })", "RangeError|")]
    [InlineData("import.source('./d.json')", "SyntaxError|d.json")]
    [InlineData("import.source('./c.cjs')", "SyntaxError|c.cjs")]
    [InlineData("import.source('./bad.js')", "SyntaxError|bad.js")]
    [InlineData("import.source('./none.js')", "TypeError|")]
    public async Task ACallLoadsTheModuleAloneAndRejects(string call, string expected)
        => Assert.Equal(expected, await Run(Report(call)));

    // What the importer requests in the evaluation phase is loaded, and does not evaluate, since linking comes first.
    [Theory]
    [InlineData("static.js", "SyntaxError|static.js,b.js,a.js")]
    [InlineData("both.js", "SyntaxError|both.js,a.js,b.js")]
    [InlineData("reexport.js", "SyntaxError|reexport.js,a.js")]
    [InlineData("lost.js", "TypeError|lost.js")]
    public async Task ADeclarationFailsToLink(string importer, string expected)
        => Assert.Equal(expected, await Run(Report($"import('./{importer}')")));

    [Fact]
    public async Task ABindingNamedSourceIsNoPhase()
        => Assert.Equal("b,a,1,fulfilled|names.js,a.js,b.js", await Run(Report("import('./names.js')")));

    [Fact]
    public async Task TheModuleCanStillBeImported()
        => Assert.Equal("SyntaxError,b,a,fulfilled|a.js,b.js", await Run(Report("import.source('./a.js')") + Report("import('./a.js')")));

    [Fact]
    public void APlainRealmDoesNotAskItsLoader()
    {
        using var ctx = new JSContext();
        var asked = false;
        ctx.HostImportModule = _ =>
        {
            asked = true;
            return Task.FromResult<JSValue>(JSUndefined.Value);
        };
        ctx.Eval("var name; import.source('./a.js').catch(e => { name = e.name; });");
        Assert.Equal("SyntaxError", ctx.Eval("name").ToString());
        Assert.False(asked);
    }
}
