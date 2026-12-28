using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;

namespace Broiler.JavaScript.Integration.Tests;

// Two checks on global names that test262 reads: language/global-code/decl-lex-restricted-global.js (a script's lexical
// declaration may not take the name of a non-configurable global property) and
// language/identifier-resolution/assign-to-global-undefined.js (a strict assignment's target is resolved before its
// right-hand side runs).
public class GlobalBindingEarlyChecksTests
{
    private static string Eval(params string[] scripts)
    {
        using var context = new JSContext();
        var result = "";
        foreach (var script in scripts)
            result = context.Eval(script).ToString();
        return result;
    }

    private static void Throws(string error, params string[] scripts)
        => Assert.StartsWith(error, Assert.ThrowsAny<JSException>(() => Eval(scripts)).Error.ToString());

    [Theory]
    [InlineData("let undefined;")]
    [InlineData("const NaN = 1;")]
    [InlineData("class Infinity {}")]
    [InlineData("'use strict'; let undefined;")]
    public void ScriptLexicalMayNotTakeARestrictedGlobalName(string script)
        => Throws("SyntaxError", script);

    [Fact]
    public void ScriptLexicalMayNotTakeAnEarlierScriptsVar()
        => Throws("SyntaxError", "var x = 1;", "let x = 2;");

    // Nor may any declaration of a script take the name of an earlier script's let, const or class
    // (language/global-code/script-decl-lex-lex.js and script-decl-var-collision.js).
    [Theory]
    [InlineData("let taken;")]
    [InlineData("const taken = 1;")]
    [InlineData("class taken {}")]
    [InlineData("var taken;")]
    [InlineData("{ var taken; }")]
    [InlineData("for (var taken of []);")]
    [InlineData("function taken() {}")]
    [InlineData("function* taken() {}")]
    public void ScriptMayNotRedeclareAnEarlierScriptsLexical(string declaration)
    {
        foreach (var earlier in new[] { "let taken = 5;", "const taken = 5;", "class taken { static toString() { return '5'; } }" })
        {
            using var context = new JSContext();
            context.Eval(earlier);
            var error = Assert.ThrowsAny<JSException>(() => context.Eval("var a = 1; function b() {} let c; " + declaration));
            Assert.StartsWith("SyntaxError", error.Error.ToString());
            Assert.Equal("undefined,undefined,undefined,5", context.Eval("[typeof a, typeof b, typeof c, taken].join()").ToString());
        }
    }

    // A block function gets no var where an earlier script's lexical binding has its name (B.3.2.2): the script runs, and the
    // name means that binding outside the block.
    [Theory]
    [InlineData("{ function taken() {} } '' + taken", "5")]
    [InlineData("var r = '' + taken; { function taken() {} } r", "5")]
    [InlineData("{ function taken() {} var r = typeof taken; } r + taken", "function5")]
    [InlineData("if (true) function taken() {} '' + taken", "5")]
    [InlineData("switch (1) { case 1: function taken() {} } '' + taken", "5")]
    [InlineData("{ { function taken() {} } } (function () { return '' + taken; })()", "5")]
    [InlineData("{ function taken() {} } typeof taken + ('taken' in globalThis)", "numberfalse")]
    [InlineData("{ function taken() {} } '' + delete taken + taken", "false5")]
    [InlineData("{ function taken() {} } '' + eval('taken')", "5")]
    [InlineData("{ function taken() {} } (function () { return '' + eval('taken'); })()", "5")]
    [InlineData("{ function taken() {} } (function (a = eval('1')) { return (() => '' + taken)(); })()", "5")]
    [InlineData("{ function taken() {} } (function () { eval('var taken = 6'); return '' + taken; })() + taken", "65")]
    [InlineData("{ function taken() {} } var r; with ({ taken: 6 }) r = '' + taken; r + taken", "65")]
    [InlineData("eval('{ function taken() {} }'); '' + taken", "5")]
    [InlineData("(0, eval)('{ function taken() {} }'); '' + taken", "5")]
    [InlineData("(0, eval)('{ function taken() {} } String(taken)')", "5")]
    [InlineData("(0, eval)('var r = String(taken); { function taken() {} } r')", "5")]
    [InlineData("(0, eval)('if (true) function taken() {} String(taken)')", "5")]
    [InlineData("eval('switch (1) { case 1: function taken() {} } (function () { return String(taken); })()')", "5")]
    [InlineData("eval('{ function taken() {} } String(delete taken) + taken')", "false5")]
    [InlineData("eval('{ function taken() {} } var f = () => taken; String(f())')", "5")]
    public void BlockFunctionLeavesAnEarlierScriptsLexicalAlone(string script, string expected)
    {
        foreach (var keyword in new[] { "let", "const" })
        {
            using var context = new JSContext();
            context.Eval(keyword + " taken = 5;");
            Assert.Equal(expected, context.Eval(script).ToString());
            Assert.Equal("5false", context.Eval("taken + '' + ('taken' in globalThis)").ToString());
        }
    }

    [Fact]
    public void ScriptWithABlockFunctionWritesAnEarlierScriptsLexical()
    {
        using var context = new JSContext();
        context.Eval("let a = 1; const b = 1;");
        Assert.Equal("4", context.Eval("{ function a() {} } a = 2; a++; a += 1; '' + a").ToString());
        Assert.Equal("4", context.Eval("'' + a").ToString());
        var error = Assert.ThrowsAny<JSException>(() => context.Eval("{ function b() {} } b = 2;"));
        Assert.StartsWith("TypeError", error.Error.ToString());
    }

    [Fact]
    public void EvalWithABlockFunctionWritesAnEarlierScriptsLexical()
        => Assert.Equal("3,3,false", Eval("let a = 1;", "(0, eval)('{ function a() {} } a = 2; a++; var r = a;'); [r, a, 'a' in globalThis].join()"));

    [Theory]
    [InlineData("(0, eval)('{ function f() {} } typeof f') + typeof globalThis.f", "functionfunction")]
    [InlineData("(0, eval)('var r = typeof f; { function f() {} } r') + typeof f", "undefinedfunction")]
    [InlineData("(0, eval)('if (true) function f() {} typeof f') + typeof f", "functionfunction")]
    [InlineData("(0, eval)('{ function f() {} } f = 3; f') + ',' + globalThis.f", "3,3")]
    [InlineData("(0, eval)('{ function f() {} } globalThis.f = 3; f') + ',' + f", "3,3")]
    [InlineData("(0, eval)('{ function f() {} } delete f') + typeof f", "trueundefined")]
    [InlineData("globalThis.f = 1; (0, eval)('var r = f; { function f() {} } r') + typeof f", "1function")]
    public void EvalsBlockFunctionIsAGlobalPropertyOtherwise(string script, string expected)
        => Assert.Equal(expected, Eval(script));

    // Without such a binding the function is the global object's property, as it was.
    [Theory]
    [InlineData("{ function f() {} } typeof f + typeof globalThis.f", "functionfunction")]
    [InlineData("var r = typeof f; { function f() {} } r + ('f' in globalThis)", "undefinedtrue")]
    [InlineData("{ function f() {} } f = 3; '' + globalThis.f", "3")]
    [InlineData("{ function f() {} } globalThis.f = 3; '' + f", "3")]
    [InlineData("{ function f() {} } '' + delete globalThis.f", "false")]
    public void BlockFunctionIsAGlobalPropertyOtherwise(string script, string expected)
        => Assert.Equal(expected, Eval(script));

    [Theory]
    [InlineData("taken = 6; '' + taken", "6")]
    [InlineData("{ let taken = 7; '' + taken; }", "7")]
    [InlineData("(function () { var taken = 8; return '' + taken; })()", "8")]
    [InlineData("(0, eval)('let taken = 9; taken')", "9")]
    [InlineData("eval('const taken = 9; taken')", "9")]
    public void OtherUsesOfAnEarlierScriptsLexicalAreUnaffected(string script, string expected)
        => Assert.Equal(expected, Eval("let taken = 5;", script));

    [Fact]
    public void ScriptMayRedeclareAnEarlierScriptsVarAndFunction()
        => Assert.Equal("function,2", Eval("var v = 1; function f() {}", "function v() {} var f; var w = 2;", "var w; typeof v + ',' + w"));

    // The check precedes every declaration, so the refused script leaves nothing behind.
    [Fact]
    public void RefusedScriptDeclaresNothing()
    {
        using var context = new JSContext();
        Assert.ThrowsAny<JSException>(() => context.Eval("var a = 1; function b() {} let c; let undefined;"));
        Assert.Equal("undefined,undefined,undefined", context.Eval("[typeof a, typeof b, typeof c].join()").ToString());
    }

    [Theory]
    [InlineData("let Array = 5; '' + Array", "5")]
    [InlineData("globalThis.p = 1; '' + p", "1")]
    [InlineData("eval('let undefined = 3; undefined')", "3")]
    [InlineData("(0, eval)('let undefined = 3; undefined')", "3")]
    [InlineData("(function () { let undefined = 3; return undefined; })()", "3")]
    [InlineData("Function('let undefined = 3; return undefined')()", "3")]
    [InlineData("{ let undefined = 3; '' + undefined; }", "3")]
    public void OtherLexicalsAreUnaffected(string script, string expected)
        => Assert.Equal(expected, Eval(script));

    [Fact]
    public void ScriptLexicalMayShadowAConfigurableProperty()
        => Assert.Equal("2", Eval("globalThis.p = 1;", "let p = 2; '' + p"));

    [Theory]
    [InlineData("'use strict'; undeclared = (this.undeclared = 5);")]
    [InlineData("'use strict'; undeclared = (globalThis.undeclared = 5, function () {});")]
    [InlineData("'use strict'; (0, eval)('\"use strict\"; undeclared = (globalThis.undeclared = 5)');")]
    [InlineData("'use strict'; (function* () { undeclared = yield 1; })().next(); undeclared = 1;")]
    public void StrictAssignmentResolvesItsTargetFirst(string script)
        => Throws("ReferenceError", script);

    // A pattern's target is resolved before its value is read, its iterator stepped or its default run (13.15.5.3 to 13.15.5.5).
    [Theory]
    [InlineData("[u = (globalThis.u = 1)] = [];")]
    [InlineData("[a, u = (globalThis.u = 1)] = [0];")]
    [InlineData("({ p: u = (globalThis.u = 1) } = {});")]
    [InlineData("({ u = (globalThis.u = 1) } = {});")]
    [InlineData("({ u } = { get u() { globalThis.u = 1; return 2; } });")]
    [InlineData("({ p: [u = (globalThis.u = 1)] } = { p: [] });")]
    [InlineData("[{ p: u = (globalThis.u = 1) }] = [{}];")]
    [InlineData("[u] = { [Symbol.iterator]() { return { next() { globalThis.u = 1; return { done: false, value: 2 }; } }; } };")]
    [InlineData("[...u] = { [Symbol.iterator]() { return { next() { globalThis.u = 1; return { done: true }; } }; } };")]
    [InlineData("({ ...u } = { get p() { globalThis.u = 1; return 2; } });")]
    [InlineData("for ([u = (globalThis.u = 1)] of [[]]);")]
    public void StrictPatternResolvesItsTargetsFirst(string statement)
    {
        Throws("ReferenceError", "'use strict'; var a; " + statement);
        Assert.Equal("true", Eval("var a; " + statement + " '' + (u !== undefined)"));
        Assert.Equal("true", Eval("'use strict'; globalThis.u = undefined; var a; " + statement + " '' + (u !== undefined)"));
    }

    [Theory]
    // The iterator is closed, and the target before the one that throws is assigned.
    [InlineData("""
        'use strict';
        var a, log = [];
        var source = { [Symbol.iterator]() { return { next() { return { done: false, value: undefined }; }, return() { log.push('closed'); return {}; } }; } };
        try { [a = 1, u = (globalThis.u = 2)] = source; } catch (e) { log.push(e.name); }
        log.concat(a, u).join();
        """, "closed,ReferenceError,1,2")]
    // The resolution is kept over a suspension in the default.
    [InlineData("""
        'use strict';
        var names = [];
        function* f() {
            try { [u = yield] = []; } catch (e) { names.push(e.name); }
            try { ({ v = yield } = {}); } catch (e) { names.push(e.name); }
            [w = yield] = [];
        }
        var g = f(); globalThis.w = 0;
        g.next(); globalThis.u = 1; g.next(5); globalThis.v = 1; g.next(6); g.next(7);
        names.concat(u, v, w).join();
        """, "ReferenceError,ReferenceError,1,1,7")]
    // A `with` object found before the value is read keeps the write, and one that gains the name after does not take it.
    [InlineData("""
        var o = { x: 1 }, p = {}; globalThis.y = 0;
        with (o) with (p) (function () { 'use strict'; [x = 2] = []; ({ y = (p.y = 5, 3) } = {}); })();
        [o.x, y, p.y].join();
        """, "2,3,5")]
    [InlineData("function f() { eval('var v = 1; (function () { \"use strict\"; [v = 7] = []; })()'); return '' + v; } f()", "7")]
    [InlineData("'use strict'; var a, b; ({ a = 1, p: [b = 2] = [] } = {}); a + ',' + b", "1,2")]
    [InlineData("'use strict'; globalThis.k = 0; [k = function () {}] = []; k.name", "k")]
    public void StrictPatternsStoreWhereTheirTargetsResolved(string script, string expected)
        => Assert.Equal(expected, Eval(script));

    // The right-hand side runs, a generator's suspension in it included, before the assignment throws.
    [Fact]
    public void StrictAssignmentThrowsAfterItsRightSide()
        => Assert.Equal("ReferenceError,5", Eval("""
            'use strict';
            var name;
            var g = (function* () { try { undeclared = yield; } catch (e) { name = e.name; } })();
            g.next();
            globalThis.undeclared = 5;
            g.next(6);
            name + ',' + globalThis.undeclared;
        """));

    [Theory]
    [InlineData("undeclared = (this.undeclared = 5, 6); '' + undeclared", "6")]
    [InlineData("'use strict'; globalThis.known = 1; known = (globalThis.known = 5, 6); '' + known", "6")]
    [InlineData("'use strict'; globalThis.known = 1; try { known = (delete globalThis.known, 6); } catch (e) { e.name }", "ReferenceError")]
    [InlineData("function f() { eval('var v = 1; (function () { \"use strict\"; v = 7; })()'); return '' + v; } f()", "7")]
    [InlineData("var o = { v: 1 }; with (o) { (function () { 'use strict'; v = 8; })(); } '' + o.v", "8")]
    public void OtherAssignmentsAreUnaffected(string script, string expected)
        => Assert.Equal(expected, Eval(script));

    [Fact]
    public void StrictAssignmentReachesAnEarlierScriptsBinding()
        => Assert.Equal("3,4", Eval("var a = 1; let b = 2;", "'use strict'; a = 3; b = 4; a + ',' + b"));

    // A direct eval's block function leaves alone the let, const or class of the code that calls the eval, in a script or a
    // function, and the name means it outside the block (B.3.2.3). The answers are Node's.
    [Theory]
    [InlineData("let a = 5; var r = eval('{ function a() {} } a'); [r, a].join()", "5,5")]
    [InlineData("const a = 5; [eval('{ function a() {} } a'), a].join()", "5,5")]
    [InlineData("class a { static toString() { return 'C'; } } [eval('{ function a() {} } a'), a].join()", "C,C")]
    [InlineData("let a = 5; [eval('if (true) function a() {} a'), a].join()", "5,5")]
    [InlineData("let a = 5; [eval('switch (1) { case 1: function a() {} } a'), a].join()", "5,5")]
    [InlineData("let a = 5; eval('{ function a() {} } a++; a += 1'); '' + a", "7")]
    [InlineData("let a = 5; eval('{ function a() {} }'); '' + ('a' in globalThis)", "false")]
    [InlineData("{ let a = 5; [eval('{ function a() {} } a'), a].join(); }", "5,5")]
    [InlineData("(function () { let a = 5; return [eval('{ function a() {} } a'), a].join(); })()", "5,5")]
    [InlineData("(function () { { let a = 5; return [eval('{ function a() {} } a'), a].join(); } })()", "5,5")]
    [InlineData("(function () { let a = 5; return [eval('if (true) function a() {} a'), a].join(); })()", "5,5")]
    [InlineData("(function () { let a = 5; return [eval('switch (1) { case 1: function a() {} } a'), a].join(); })()", "5,5")]
    [InlineData("(function () { let a = 5; eval('{ function a() {} } a = 6'); return '' + a; })()", "6")]
    [InlineData("(function () { let a = 5; return '' + eval('{ function a() {} } (() => a)()'); })()", "5")]
    [InlineData("(function () { let a = 5; return '' + eval('eval(\"{ function a() {} } a\")'); })()", "5")]
    [InlineData("(function () { let a = 5; return '' + eval('{ function a() { return 7; } a(); }'); })()", "7")]
    [InlineData("(function () { for (let a = 5; ;) return '' + eval('{ function a() {} } a'); })()", "5")]
    [InlineData("(function () { let a = 5; return (function () { return eval('{ function a() {} } typeof a') + typeof a; })() + a; })()", "functionfunction5")]
    [InlineData("(function (a) { return eval('{ function a() {} } typeof a') + typeof a; })(5)", "functionfunction")]
    [InlineData("(function () { try { throw 5; } catch (a) { return eval('{ function a() {} } typeof a') + typeof a; } })()", "numbernumber")]
    [InlineData("eval('{ function a() {} } typeof a') + typeof a + delete a + typeof a", "functionfunctiontrueundefined")]
    [InlineData("eval('{ function* a() {} } typeof a') + ('a' in globalThis)", "undefinedfalse")]
    public void DirectEvalsBlockFunctionLeavesItsCallersLexicalAlone(string script, string expected)
        => Assert.Equal(expected, Eval(script));

    // In eval code the name of the caller's catch parameter means the parameter, whatever the eval code declares (B.3.4): the
    // var or function is the variable environment's, and seen once the clause is left. The answers are Node's, but for a
    // pattern's name after the clause and an eval's var of it, which Node refuses and the specification does not.
    [Theory]
    [InlineData("try { throw 5; } catch (a) { eval('{ function a() {} } typeof a') + typeof a; }", "numbernumber")]
    [InlineData("try { throw 5; } catch (a) { eval('{ function a() {} } typeof a'); } typeof a", "function")]
    [InlineData("try { throw 5; } catch (a) { eval('{ function a() {} } a = 6'); '' + a; }", "6")]
    [InlineData("try { throw 5; } catch (a) { eval('if (true) function a() {} typeof a') + typeof a; }", "numbernumber")]
    [InlineData("try { throw 5; } catch (a) { eval('switch (1) { case 1: function a() {} } typeof a') + typeof a; }", "numbernumber")]
    [InlineData("try { throw 5; } catch (a) { eval('{ function a() {} } (() => typeof a)()'); }", "number")]
    [InlineData("try { throw 5; } catch (a) { try { throw 6; } catch (a) { eval('{ function a() {} } a') + '' + a; } }", "66")]
    [InlineData("var a = 1; try { throw 5; } catch (a) { eval('var r = typeof a; { function a() {} } r') + typeof a; }", "numbernumber")]
    [InlineData("var a = 1; try { throw 5; } catch (a) { eval('{ function a() {} }'); } typeof a", "function")]
    [InlineData("let a = 1; try { throw 5; } catch (a) { eval('{ function a() {} } typeof a'); } typeof a + ('a' in globalThis)", "numberfalse")]
    [InlineData("try { throw [5]; } catch ([a]) { eval('{ function a() {} } typeof a') + typeof a; }", "numbernumber")]
    [InlineData("try { throw [5]; } catch ([a]) { eval('{ function a() {} } a = 6'); '' + a; }", "6")]
    [InlineData("try { throw [5]; } catch ([a]) { eval('{ function a() {} }'); } typeof a", "function")]
    [InlineData("(function () { try { throw [5]; } catch ([a]) { return eval('{ function a() {} } typeof a') + typeof a; } })()", "numbernumber")]
    [InlineData("(function () { try { throw { a: 5 }; } catch ({ a }) { return eval('{ function a() {} } typeof a') + typeof a; } })()", "numbernumber")]
    [InlineData("(function () { try { throw { b: [5] }; } catch ({ b: [a = 1] }) { eval('{ function a() {} } a++'); return '' + a; } })()", "6")]
    [InlineData("(function () { try { throw [5]; } catch ([a]) { return eval('if (true) function a() {} typeof a') + typeof a; } })()", "numbernumber")]
    [InlineData("(function () { try { throw [5]; } catch ([a]) { eval('var a = 6'); var r = a; } return r + typeof a; })()", "6undefined")]
    [InlineData("(function () { try { throw [5]; } catch ([a]) { { function a() {} } } return typeof a; })()", "undefined")]
    public void EvalCodesNameOfACatchParameterIsTheParameter(string script, string expected)
        => Assert.Equal(expected, Eval(script));
}
