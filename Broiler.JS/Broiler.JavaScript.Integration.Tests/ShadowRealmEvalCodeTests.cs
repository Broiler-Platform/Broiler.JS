using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

// ShadowRealm.prototype.evaluate runs its source as indirect eval code of its realm (PerformShadowRealmEval), so that each call
// has lexical bindings of its own (test262 built-ins/ShadowRealm/prototype/evaluate/globalthis-config-only-properties.js).
public class ShadowRealmEvalCodeTests
{
    private static string Eval(string expression)
    {
        using var context = new JSContext(experimentalFeatures: JavaScriptFeatureFlags.AllExperimentalEs2026);
        return context.Eval("var r = new ShadowRealm(); try { String(" + expression + "); } catch (e) { e.name; }").ToString();
    }

    [Theory]
    [InlineData("(r.evaluate('const a = 1; let b = 2; class C {}'), r.evaluate('const a = 3; let b = 4; class C {}; a + b'))", "7")]
    [InlineData("(r.evaluate('let a = 1;'), r.evaluate('typeof a'))", "undefined")]
    [InlineData("(r.evaluate('var v = 1; function f() { return v; }'), r.evaluate('v++; f()'))", "2")]
    [InlineData("(r.evaluate('var v = 1;'), r.evaluate('delete globalThis.v + typeof v'))", "trueundefined")]
    [InlineData("(r.evaluate('\"use strict\"; var v = 1;'), r.evaluate('typeof v'))", "undefined")]
    [InlineData("(f => (f(), f()))(r.evaluate('let n = 0; () => ++n'))", "2")]
    [InlineData("r.evaluate('let z = 5; eval(\"z + 1\")')", "6")]
    [InlineData("r.evaluate('(callback) => { let k = 1; return callback() + k; }')(() => r.evaluate('let k = 5; k'))", "6")]
    [InlineData("r.evaluate('let let;')", "SyntaxError")]
    [InlineData("r.evaluate('let q; var q;')", "SyntaxError")]
    [InlineData("r.evaluate('new.target')", "SyntaxError")]
    [InlineData("r.evaluate('throw new SyntaxError')", "TypeError")]
    [InlineData("r.evaluate('this === globalThis')", "true")]
    public void Evaluate(string expression, string expected) => Assert.Equal(expected, Eval(expression));
}
