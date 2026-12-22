using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Broiler.JavaScript.Modules;

namespace Broiler.JavaScript.Modules.Tests;

/// <summary>
/// A CommonJS module is the body of a function: what it declares at its top level is its own, and none of it reaches the global
/// object. It was compiled as a script, whose variables are the global object's, so two modules shared a <c>var</c>. The
/// expected values are node's.
/// </summary>
public class CommonJsScopeTests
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

    private static async Task<string> Run(string main, string c, string e = "")
    {
        var files = new Dictionary<string, string>
        {
            [Main] = main,
            ["file:///app/c.cjs"] = c,
            ["file:///app/e.cjs"] = e,
            ["file:///app/x.js"] = "export const x = 3;",
        };
        using var context = new MemoryModuleContext(files);
        await context.RunScriptAsync(main, Main, uniqueModuleID: Main);
        return context.Eval("String(globalThis.r)").ToString();
    }

    // The value of the module's `exports.r`.
    private static Task<string> Result(string source)
        => Run("import c from './c.cjs'; globalThis.r = c.r;", source);

    [Theory]
    [InlineData("var v = 5;", "var v = 6;")]
    [InlineData("function v() { } v = 5;", "function v() { } v = 6;")]
    [InlineData("let v = 5; const k = 1; class K { }", "let v = 6; const k = 2; class K { }")]
    [InlineData("{ function v() { } } v = 5;", "if (1) function v() { } v = 6;")]
    [InlineData("eval('var v = 5');", "eval('function v() { }'); v = 6;")]
    [InlineData("'use strict'; var v = 5;", "'use strict'; var v = 6;")]
    public async Task Each_Module_Has_Its_Own_Declarations(string c, string e)
        => Assert.Equal("5,6,undefined,undefined", await Run(
            "import d from './c.cjs'; import e from './e.cjs';"
            + " globalThis.r = [d.s(), e.s(), typeof globalThis.v, (0, eval)('typeof v')].join();",
            c + " exports.s = () => v;", e + " exports.s = () => v;"));

    [Fact]
    public async Task Function_Declarations_Are_The_Modules_Own()
        => Assert.Equal("5,6,undefined", await Run(
            "import d from './c.cjs'; import e from './e.cjs'; globalThis.r = [d.s(), e.s(), typeof globalThis.f].join();",
            "exports.s = () => f(); function f() { return 5; }", "exports.s = () => f(); function f() { return 6; }"));

    [Fact]
    public async Task A_Module_That_Requires_Another_Keeps_Its_Variables()
        => Assert.Equal("ce1", await Run(
            "import c from './c.cjs'; globalThis.r = c.r;",
            "var v = 'c'; exports.early = 1; var o = require('./e.cjs'); exports.r = v + o.r;",
            "var v = 'e'; exports.r = v + require('./c.cjs').early;"));

    [Theory]
    [InlineData("var v = 1; let w = 2; exports.r = (function () { return eval('v + w + typeof require'); })();", "3function")]
    [InlineData("var toString = 1; exports.r = [toString, typeof globalThis.toString].join();", "1,function")]
    [InlineData("exports.r = typeof parseInt; var parseInt = 1;", "undefined")]
    [InlineData("g = 4; exports.r = globalThis.g;", "4")]
    [InlineData("var v = 1; (0, eval)('var i = 2'); exports.r = [(0, eval)('typeof v'), globalThis.i].join();", "undefined,2")]
    [InlineData("var v = 1; exports.r = Function('return typeof v')();", "undefined")]
    [InlineData("exports.r = [arguments.length, arguments[0] === exports, this === exports, new.target].join();", "5,true,true,")]
    [InlineData("exports.r = 1; if (exports.r) return; exports.r = 2;", "1")]
    [InlineData("var exports; var module; exports.r = typeof exports + typeof module;", "objectobject")]
    [InlineData("#!/usr/bin/env node\nvar a = 1; exports.r = a;", "1")]
    [InlineData("exports.r = 3 // no line end", "3")]
    public async Task The_Module_Is_A_Function_Body(string source, string expected)
        => Assert.Equal(expected, await Result(source));

    [Theory]
    [InlineData("let require = 1;")]
    [InlineData("}); (function () { exports.r = 1;")]
    [InlineData("/*")]
    public async Task What_No_Function_Body_Holds_Is_A_SyntaxError(string source)
        => Assert.Equal("SyntaxError", await Run("globalThis.r = await import('./c.cjs').then(() => 'loaded', e => e.name);", source));

    [Fact]
    public async Task Import_Calls_Load_Modules()
        => Assert.Equal("6", await Run(
            "import c from './c.cjs'; globalThis.r = (await c.p).x + (await c.q).x;",
            "exports.p = import('./x.js'); exports.q = eval(\"import('./x.js')\");"));

    // The function's head is on the module's first line, and no position tells of it.
    [Fact]
    public async Task A_Stack_Trace_Has_The_Sources_Positions()
        => Assert.Equal("c.cjs:1,16|c.cjs:1,49|c.cjs:2,3", await Run(
            "import c from './c.cjs'; globalThis.r = (c.a + c.b).match(/c\\.cjs:\\d+,\\d+/g).join('|');",
            "function a() { return new Error('a').stack; }   exports.a = a();\n  exports.b = new Error('b').stack;"));

    // The eval code that calls require() still runs while the module is compiled, and the module is no part of it.
    [Theory]
    [InlineData("eval(\"require('./c.cjs')\")")]
    [InlineData("(globalThis.require = require, (0, eval)(\"require('./c.cjs')\"))")]
    [InlineData("(function (local) { var v = 'outer'; return eval(\"require('./c.cjs')\"); })(1)")]
    [InlineData("(function (local) { 'use strict'; return eval(\"require('./c.cjs')\"); })(1)")]
    [InlineData("(function (local) { return eval(\"eval(\\\"require('./c.cjs')\\\")\"); })(1)")]
    [InlineData("(function (local) { with ({ v: 9, exports: 3 }) return eval(\"require('./c.cjs')\"); })(1)")]
    [InlineData("new (class extends Object { constructor() { super(); this.p = eval(\"require('./c.cjs')\"); } })().p")]
    public async Task A_Module_Eval_Code_Requires_Is_No_Eval_Code(string require)
        => Assert.Equal("object,5,undefined,number,undefined|undefined,undefined,undefined,undefined", await Run(
            "import e from './e.cjs'; globalThis.r = e.r.r + '|'"
            + " + [typeof globalThis.v, typeof globalThis.f, typeof globalThis.b, typeof globalThis.q].join();",
            "var v = 5; function f() { } { function b() { } } eval('var q = 1');"
            + " exports.r = [typeof arguments, v, typeof local, typeof q, typeof new.target].join();",
            "exports.r = " + require + ";"));
}
