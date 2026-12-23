using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Broiler.JavaScript.Modules;

namespace Broiler.JavaScript.Modules.Tests;

/// <summary>
/// What a module's import and export declarations, <c>import()</c> and <c>import.meta</c> answer in each of their forms. They are
/// lowered from the shared library's tree and its module record (milestone SJL-15.5, commit 7a), which moved none of these.
/// </summary>
public class ModuleItemTests
{
    private const string Main = "file:///app/main.js";

    private sealed class MemoryModuleContext(Dictionary<string, string> files) : JSModuleContext
    {
        protected override string Resolve(string dirPath, string relativePath)
            => Uri.TryCreate(new Uri(dirPath), relativePath, out var url) ? url.AbsoluteUri : null!;

        protected override string GetModuleDirectory(string fullPath) => fullPath;

        protected override Task<string> ReadModuleSourceAsync(JSModule module)
            => Task.FromResult(files.TryGetValue(module.filePath, out var source) ? source : throw new FileNotFoundException(module.filePath));
    }

    internal static async Task<string> Run(string main, string dependency)
    {
        var files = new Dictionary<string, string> { [Main] = main, ["file:///app/d.js"] = dependency };
        using var context = new MemoryModuleContext(files);
        await context.RunScriptAsync(main, Main, uniqueModuleID: Main);
        return context.Eval("String(globalThis.r)").ToString();
    }

    [Theory]
    [InlineData("export default function () { }", "default")]
    [InlineData("export default async function* () { }", "default")]
    [InlineData("export default function f() { }", "f")]
    [InlineData("export default (function () { });", "default")]
    [InlineData("export default ((() => { }));", "default")]
    [InlineData("export default (function f() { });", "f")]
    [InlineData("export default (0, function () { });", "")]
    [InlineData("export default class { }", "default")]
    [InlineData("export default (class { static n = this.name });", "default")]
    [InlineData("export default class C { }", "C")]
    [InlineData("export default class { static name = 'own' }", "own")]
    public async Task A_Default_Exports_Name(string source, string expected)
        => Assert.Equal(expected, await Run("import d from './d.js'; globalThis.r = d.name;", source));

    [Theory]
    [InlineData("export const { a, b: [c, ...d], ...e } = { a: 1, b: [2, 3], z: 4 };", "a,c,d,e")]
    [InlineData("export { x as 'p q', x as y, x }; let x; export var v; export function f() { } export class C { }", "C,f,p q,v,x,y")]
    [InlineData(@"export let \u0061b; const c = 1; export { \u0063 as d }; export function \u{65}f() { }", "ab,d,ef")]
    [InlineData("import * as n from './d.js'; import { x as i } from './d.js'; export let x; export { n, i };", "i,n,x")]
    [InlineData("export * as n from './d.js'; export { default as m } from './d.js'; export default 1;", "default,m,n")]
    public async Task A_Modules_Exports(string source, string expected)
        => Assert.Equal(expected, await Run("import * as ns from './d.js'; globalThis.r = Object.keys(ns).join();", source));

    // The dependency runs first, while main's bindings are instantiated and not yet evaluated.
    [Theory]
    [InlineData("export default function () { return typeof m; }", "function")]
    [InlineData("export default function* f() { }", "function")]
    [InlineData("export default class { }", "ReferenceError")]
    [InlineData("export default (function () { });", "ReferenceError")]
    [InlineData("export default 1;", "ReferenceError")]
    public async Task A_Default_Export_Before_Its_Module_Runs(string source, string expected)
        => Assert.Equal(expected, await Run("import './d.js'; " + source,
            "import m from './main.js'; try { globalThis.r = typeof m; } catch (e) { globalThis.r = e.name; }"));

    [Theory]
    [InlineData("const o = []; await import((o.push(1), './d.js'), (o.push(2), undefined)); globalThis.r = o.join();", "1,2")]
    [InlineData("globalThis.r = (await import(`./${'d'}.js`)).x;", "3")]
    [InlineData("globalThis.r = await import('./d.js', 1).catch(e => e.name);", "TypeError")]
    [InlineData("for (let i = 0; i < 2; i++) globalThis.r = (await import('./d.js')).x + i;", "4")]
    [InlineData("import.meta.k = 1; globalThis.r = [(() => import.meta)() === import.meta, { ...import.meta }.k].join();", "true,1")]
    public async Task Import_Calls_And_Import_Meta(string source, string expected)
        => Assert.Equal(expected, await Run(source, "export const x = 3;"));
}
