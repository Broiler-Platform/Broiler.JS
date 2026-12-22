using System.Reflection;
using Broiler.JavaScript.Ast.Misc;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Compiler.Tests;

/// <summary>
/// The join of the compiler's two trees (milestone SJL-15.5, commit 4a; row SC1). A compile whose join is dropped gives the
/// same answers from the bridged tree, so nothing else shows that the expressions are lowered from the shared one.
/// </summary>
public class SharedJoinTests
{
    private static readonly FieldInfo Join = typeof(FastCompiler).GetField("sharedJoin", BindingFlags.Instance | BindingFlags.NonPublic)
        ?? throw new InvalidOperationException("FastCompiler.sharedJoin not found");

    [Theory]
    // Each shape the bridge does not build one node for one node.
    [InlineData(";{};;{ ; {} }\n'use strict';;1")]
    [InlineData("function f(a, [b, , c = 1], { d, e: g = 2, ['h']: i, ...j }, ...[k]) { ; } var { l, m: [n], ...o } = { m: [] };")]
    [InlineData("({ p, q = 1, r: s[0], t: { u }, ...v } = {}); [w, , x.y = 2, [z], ...a[0]] = [];")]
    [InlineData("var f = a => a, g = (a) => ({ a, b: a }), h = async ({ a }, [b] = []) => { await a; }, i = (a = 1, ...b) => { };")]
    [InlineData("if (a) function b() { } else function c() { } function d(b) { if (b) function b() { } }")]
    [InlineData("class A extends (0, B) { static #a = 1; b = 2; 'c'; 3 = 4; static { ; var d; } get e() { return #a in this; } set e(f) { } constructor() { super(); super.x; } [g]() { } async *h() { yield; yield* 1; } }")]
    [InlineData("class A { accessor a = 1; static accessor #b; static { } 'constructor'() { } static constructor() { } get; static; 1n = 2; } (class B { }); @c class D { @e.f m() { } @g() static #h = 1; }")]
    [InlineData("var o = { a, 'b': 1, 2: 3, [c]: 4, d() { }, get e() { return 1; }, set e(f) { }, async *g() { }, ...h, if: 5 };")]
    [InlineData("a?.b.c?.[d](e)?.f; new (g()).h(...i); new j; k`l${m}n${`o`}p`; `q`; r.if; (s, t); ((u)); -(1); delete (v).w;")]
    [InlineData("for (let i = 0, f = () => i; i < 2; i++) f(i); for (var [a, b = 1] of []) ; for (c.d in e) { } for ({ g, h: [i] } of j) ; for (k = 1; ;) break;")]
    [InlineData("l: for (;;) { switch (a) { case b: ; c; default: { } } do ; while (d); while (e) continue l; }")]
    [InlineData("try { a; } catch ({ b, c: [d] }) { b; } finally { } try { } catch { } with (e) f; throw function g() { return new.target; };")]
    [InlineData("x ||= y &&= z ?? 1; a **= 2; b = 1n + 0x10;")]
    [InlineData("\\u0061bc; var \\u{62} = { \\u0063: 1 }; this; null; /a[/]b/gi; '\\x41'; 1_0; import('a');")]
    public void A_Script_Is_Joined(string source) => AssertJoined(source, isModule: false);

    [Theory]
    [InlineData("import a, { b as c, default as d } from 'x'; import * as e from 'y'; export { c as 'f', e }; export * from 'z'; export * as g from 'z'; a;")]
    [InlineData("export default function () { } export const { a, b: [c] } = {}; export function d() { } export class E { } await a;")]
    [InlineData("export default class { static a = 1 }")]
    [InlineData("export default (1, 2);")]
    public void A_Module_Is_Joined(string source) => AssertJoined(source, isModule: true);

    // A lexical `for` head's expressions are lowered from the shared tree, with the patterns of the functions, the classes
    // and the assignments in them; only the patterns the head itself declares are not kept. From commit 5d until this test
    // each of these threw at compile time.
    [Theory]
    [InlineData("for (let f = function () { var { a } = { a: 1 }; return a; }; ; ) { r = f(); break; }", 1)]
    [InlineData("for (let f = () => { let [a] = [2]; return a; }; ; ) { r = f(); break; }", 2)]
    [InlineData("for (let f = function () { try { throw [3]; } catch ([a]) { return a; } }; ; ) { r = f(); break; }", 3)]
    [InlineData("for (let f = function () { for (var { a } of [{ a: 4 }]) return a; }; ; ) { r = f(); break; }", 4)]
    [InlineData("var a; for (let i = ({ a } = { a: 5 }).a; ; ) { r = i; break; }", 5)]
    [InlineData("for (let i = 0; i < 7; i++, (({ x }) => { var { y } = { y: x }; r = y; })({ x: i - 1 })) ;", 6)]
    [InlineData("for (let i = 0; (() => { var { y } = { y: i }; r = y; return i < 7; })(); i++) ;", 7)]
    [InlineData("for (let f = class { static { var { a } = { a: 8 }; this.x = a; } }; ; ) { r = f.x; break; }", 8)]
    [InlineData("for (let { a = (() => { var { b } = { b: 9 }; return b; })() } = {}; ; ) { r = a; break; }", 9)]
    public void A_Pattern_Inside_A_Lexical_Heads_Expression_Is_Lowered(string source, int expected)
    {
        using var context = new JSContext();
        Assert.Equal(expected, context.Eval("(function () { var r; " + source + " return r; })()").IntValue);
    }

    // A decorated class and its elements start at the token after the last decorator (commit 6b), which no node of the shared
    // tree does; the source text toString answers shows it.
    [Theory]
    [InlineData("@d class A { }", "class A { }")]
    [InlineData("@d @d /* c */ // e\n  class A { m() { } }", "class A { m() { } }")]
    public void A_Decorated_Classs_Text_Starts_After_Its_Decorators(string source, string expected)
    {
        using var context = new JSContext();
        Assert.Equal(expected, context.Eval("var d = x => x; " + source + "; A.toString()").ToString());
    }

    private static void AssertJoined(string source, bool isModule)
    {
        using var context = new JSContext();
        var compiler = new FastCompiler(new StringSpan(source), new JSCompilationOptions { IsModule = isModule, AllowTopLevelAwait = isModule }, "test.js");
        Assert.NotNull(Join.GetValue(compiler));
    }
}
