using System.Threading.Tasks;

namespace Broiler.JavaScript.Modules.Tests;

/// <summary>
/// A module that eval code's <c>import()</c> is the first to load is a module like any other. It was compiled as eval code, since
/// the eval was still running, and refused with a SyntaxError (milestone SJL-15.5, commit 7c).
/// </summary>
public class ImportFromEvalCodeTests
{
    [Theory]
    [InlineData("eval(\"import('./d.js')\")")]
    [InlineData("(0, eval)(\"import('./d.js')\")")]
    [InlineData("eval(\"'use strict'; import('./d.js')\")")]
    [InlineData("eval(\"(() => import('./d.js'))()\")")]
    [InlineData("eval(\"eval(\\\"import('./d.js')\\\")\")")]
    [InlineData("eval(\"Function(\\\"return import('./d.js')\\\")()\")")]
    [InlineData("(function (q) { return eval(\"import('./d.js')\"); })(1)")]
    [InlineData("new (class { #p = 1; m() { return eval(\"import('./d.js')\"); } })().m()")]
    [InlineData("new (class extends Object { constructor() { super(); this.p = eval(\"import('./d.js')\"); } })().p")]
    public async Task Eval_Code_Loads_A_Module(string import)
        => Assert.Equal("1", await ModuleItemTests.Run("globalThis.r = (await " + import + ").x;", "export const x = 1;"));

    // Nothing of the eval's own context reaches the module.
    [Theory]
    [InlineData("export const x = typeof this;", "undefined")]
    [InlineData("var q = 5; { function b() { } } export const x = [q, typeof globalThis.q, typeof b].join();", "5,undefined,undefined")]
    [InlineData("export const x = typeof import.meta;", "object")]
    [InlineData("let k = 4; export const x = eval('k + 1');", "5")]
    [InlineData("export const x = await Promise.resolve(6);", "6")]
    [InlineData("export const x = (() => { try { return local; } catch (e) { return e.name; } })();", "ReferenceError")]
    [InlineData("function f() { return new.target; } export const x = String(f());", "undefined")]
    public async Task The_Module_Is_No_Eval_Code(string module, string expected)
        => Assert.Equal(expected, await ModuleItemTests.Run(
            "globalThis.r = (await (function (local) { return eval(\"import('./d.js')\"); })(1)).x;", module));
}
