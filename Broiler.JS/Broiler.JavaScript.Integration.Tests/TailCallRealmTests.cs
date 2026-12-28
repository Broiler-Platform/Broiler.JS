using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Storage;

namespace Broiler.JavaScript.Integration.Tests;

// A call in tail position is made once the function that makes it has returned, but still in that function's realm: a target
// with no realm of its own throws that realm's TypeError, as it does for a call that is no tail call (test262
// built-ins/Proxy/revocable/tco-fn-realm.js). Tail calls are made in script host mode only.
public class TailCallRealmTests
{
    private const string Revoked = "var p = Proxy.revocable(function () {}, {}); p.revoke(); ";

    // The realm whose TypeError the body, a strict function of the other realm, throws when the main realm calls it.
    private static string ThrowingRealm(string body, string argument)
    {
        var options = new JSContextOptions { ScriptHostMode = true };
        using var other = new JSContext(options: options);
        var function = other.Eval("(function (x) { 'use strict'; " + body + " })");
        var otherTypeError = other.Eval("TypeError");
        using var main = new JSContext(options: options);
        main[KeyStrings.GetOrCreate("callee")] = function;
        main[KeyStrings.GetOrCreate("OtherTypeError")] = otherTypeError;
        return main.Eval("""
            'use strict';
            (function () {
                try { callee(ARGUMENT); } catch (e) {
                    return e instanceof OtherTypeError ? 'other' : e instanceof TypeError ? 'main' : String(e);
                }
                return 'no throw';
            })();
            """.Replace("ARGUMENT", argument)).ToString();
    }

    [Theory]
    [InlineData(Revoked + "CALL p.proxy();", "", "other")]
    [InlineData("var u; CALL u();", "", "other")]
    [InlineData("var u = {}; CALL u();", "", "other")]
    [InlineData("var u = {}; CALL u.m();", "", "other")]
    [InlineData("var p = new Proxy(function () {}, { apply: 1 }); CALL p();", "", "other")]
    [InlineData("var p = new Proxy({}, {}); CALL p();", "", "other")]
    [InlineData("var u; function g() { return u(); } CALL g();", "", "other")]
    [InlineData("class C {} CALL C();", "", "other")]
    // The realm is the calling function's, not the proxy's, and a class's own for the error of its missing `new`.
    [InlineData("CALL x();", "(function () { " + Revoked + "return p.proxy; })()", "other")]
    [InlineData("CALL x();", "function () { var u; return u(); }", "main")]
    [InlineData("CALL x();", "class {}", "main")]
    public void ErrorOfACallIsOfTheCallingFunctionsRealm(string body, string argument, string realm)
    {
        Assert.Equal(realm, ThrowingRealm(body.Replace("CALL", "return"), argument));
        Assert.Equal(realm, ThrowingRealm(body.Replace("CALL", "var r ="), argument));
    }
}
