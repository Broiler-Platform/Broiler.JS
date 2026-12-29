using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using Broiler.JavaScript.Modules;
using Xunit;

namespace Broiler.JavaScript.Modules.Tests;

// The import text and import bytes proposals: with { type: 'text' } and { type: 'bytes' } a file is a module whose one export,
// default, is its text or a Uint8Array over an immutable ArrayBuffer of its bytes, whatever the file's name says it is.
public class TextAndBytesModuleTests
{
    private class SourceContext(Dictionary<string, byte[]> files) : JSModuleContext
    {
        public readonly List<string> Read = [];

        protected override string Resolve(string dirPath, string relativePath)
            => relativePath.StartsWith('.') ? new Uri(new Uri(dirPath), relativePath).AbsoluteUri : base.Resolve(dirPath, relativePath);

        protected override string GetModuleDirectory(string fullPath) => fullPath;

        protected override Task<string> ReadModuleSourceAsync(JSModule module)
        {
            Read.Add(module.filePath);
            return Task.FromResult(Encoding.UTF8.GetString(Find(module)));
        }

        protected byte[] Find(JSModule module)
            => files.TryGetValue(module.filePath, out var bytes) ? bytes : throw new FileNotFoundException(module.filePath);
    }

    private sealed class BytesContext(Dictionary<string, byte[]> files) : SourceContext(files)
    {
        protected override Task<byte[]> ReadModuleBytesAsync(JSModule module) => Task.FromResult(Find(module));
    }

    private const string Main = "file:///app/main.js";

    private static Dictionary<string, byte[]> Files() => new()
    {
        ["file:///app/a.js"] = Encoding.UTF8.GetBytes("export const x = 1;"),
        ["file:///app/j.json"] = Encoding.UTF8.GetBytes("{\"a\":7}"),
        ["file:///app/bad.json"] = Encoding.UTF8.GetBytes("{"),
        ["file:///app/b.bin"] = [0, 0xff, 0x80],
        ["file:///app/named.js"] = Encoding.UTF8.GetBytes("export { default as t } from './a.js' with { type: 'text' };"),
        ["file:///app/again.js"] = Encoding.UTF8.GetBytes("import b from './b.bin' with { type: 'bytes' }; import t from './a.js' with { type: 'text' }; export { b, t };"),
    };

    private static async Task<string> Run(JSModuleContext ctx, string main)
    {
        await ctx.RunScriptAsync(main + "\nglobalThis.r = String(r);", Main, uniqueModuleID: Main);
        return ctx.Eval("globalThis.r").ToString();
    }

    private static async Task<string> Run(string main)
    {
        using var ctx = new BytesContext(Files());
        return await Run(ctx, main);
    }

    [Theory]
    [InlineData("import t from './a.js' with { type: 'text' }; const r = t;", "export const x = 1;")]
    [InlineData("import t from './bad.json' with { type: 'text' }; const r = t;", "{")]
    [InlineData("import * as ns from './a.js' with { type: 'text' }; const r = Object.keys(ns);", "default")]
    [InlineData("const ns = await import('./a.js', { with: { type: 'text' } }); const r = ns.default;", "export const x = 1;")]
    [InlineData("import defer * as ns from './a.js' with { type: 'text' }; const r = ns.default;", "export const x = 1;")]
    [InlineData("import { t } from './named.js'; const r = t;", "export const x = 1;")]
    public async Task Text(string main, string expected) => Assert.Equal(expected, await Run(main));

    [Theory]
    [InlineData("import b from './b.bin' with { type: 'bytes' }; const r = [b instanceof Uint8Array, b, b.buffer.immutable, b.byteOffset];", "true,0,255,128,true,0")]
    [InlineData("import b from './a.js' with { type: 'bytes' }; const r = b.length;", "19")]
    [InlineData("const ns = await import('./b.bin', { with: { type: 'bytes' } }); const r = ns.default;", "0,255,128")]
    public async Task Bytes(string main, string expected) => Assert.Equal(expected, await Run(main));

    // The same key is one module for each type, and one for the same type from every referrer.
    [Fact]
    public async Task EachTypeIsAModuleOfItsOwn()
        => Assert.Equal("1,true,true,7,true", await Run("""
            import { x } from './a.js'; import * as again from './again.js';
            import t from './a.js' with { type: 'text' }; import b from './b.bin' with { type: 'bytes' };
            import j from './j.json' with { type: 'json' }; import jt from './j.json' with { type: 'text' };
            const r = [x, again.t === t, again.b === b, j.a, jt === '{"a":7}'];
            """));

    [Theory]
    [InlineData("type: 'javascript'")]
    [InlineData("type: 'Text'")]
    public async Task AnyOtherTypeIsRefused(string attribute)
        => Assert.Equal("TypeError", await Run($"let r; try {{ await import('./a.js', {{ with: {{ {attribute} }} }}); }} catch (e) {{ r = e.name; }}"));

    [Theory]
    [InlineData("text")]
    [InlineData("bytes")]
    public async Task ModuleTheHostRegisteredHasNoSource(string type)
        => Assert.Equal("TypeError", await Run($"let r; try {{ await import('module', {{ with: {{ type: '{type}' }} }}); }} catch (e) {{ r = e.name; }}"));

    // A host that supplies the sources is not bypassed: the default does not read its keys from the disk.
    [Fact]
    public async Task HostThatSuppliesSourcesAloneHasNoBytes()
    {
        using var ctx = new SourceContext(Files());
        Assert.Equal("TypeError", await Run(ctx, "let r; try { await import('./b.bin', { with: { type: 'bytes' } }); } catch (e) { r = e.name; }"));
        Assert.Empty(ctx.Read);
    }

    [Fact]
    public async Task DefaultReadsTheFile()
    {
        var folder = Directory.CreateTempSubdirectory("broiler-bytes-");
        try
        {
            File.WriteAllBytes(Path.Combine(folder.FullName, "b.bin"), [1, 2, 0xfe]);
            File.WriteAllBytes(Path.Combine(folder.FullName, "t.txt"), [0xef, 0xbb, 0xbf, (byte)'h', (byte)'i']);
            using var ctx = new JSModuleContext();
            await ctx.RunScriptAsync("import b from './b.bin' with { type: 'bytes' }; import t from './t.txt' with { type: 'text' }; globalThis.r = [b, t, t.length].join();", folder.FullName);
            Assert.Equal("1,2,254,hi,2", ctx.Eval("r").ToString());
        }
        finally
        {
            folder.Delete(recursive: true);
        }
    }
}
