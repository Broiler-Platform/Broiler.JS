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
}
