using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A named function expression refers to itself by its name (ECMA-262 15.2.5) inside a generator, an async function and an
/// async generator as inside an ordinary function. The function was created before the variable of its name there, and failed
/// with a null reference on the first use of the name.
/// </summary>
public class GeneratorFunctionExpressionNameTests
{
    // A body's `#` stands for the suspension: a plain 0 in an ordinary function, a yield or an await in the others.
    private static readonly (string Suspend, string Run)[] Kinds =
    [
        ("0", "result = (function () { BODY })();"),
        ("yield 0", "{ let g = (function* () { BODY })(), s; do s = g.next(); while (!s.done); result = s.value; }"),
        ("yield 0", "{ let g = ({ *m() { BODY } }).m(), s; do s = g.next(); while (!s.done); result = s.value; }"),
        ("await 0", "(async function () { BODY })().then(v => { result = v; }, e => { result = 'rejected ' + e; });"),
        ("await 0", "(async () => { BODY })().then(v => { result = v; }, e => { result = 'rejected ' + e; });"),
        ("yield 0", DrainAsyncGenerator),
        ("await 0", DrainAsyncGenerator),
    ];

    private const string DrainAsyncGenerator =
        "(async () => { let g = (async function* () { BODY })(), s; do s = await g.next(); while (!s.done); return s.value; })()"
        + ".then(v => { result = v; }, e => { result = 'rejected ' + e; });";

    private static void AssertInEveryKind(string body, string expected)
    {
        foreach (var scriptHostMode in new[] { false, true })
        {
            foreach (var (suspend, run) in Kinds)
            {
                var program = run.Replace("BODY", body.Replace("#", suspend));

                using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHostMode });
                context.Eval("var result = '<unset>';");
                context.Execute(program);
                var actual = context.Eval("'' + result").ToString();
                Assert.True(expected == actual, $"Expected {expected}, got {actual} (ScriptHostMode {scriptHostMode}): {program}");
            }
        }
    }

    [Theory]
    [InlineData("let f = function me() { return me ? 1 : 0; }; return f();", "1")]
    [InlineData("let f = function me() { return me === f; }; return f();", "true")]
    [InlineData("#; let f = function me() { return me === f; }; #; return f();", "true")]
    [InlineData("return (function me(n) { return n ? n * me(n - 1) : 1; })(5);", "120")]
    [InlineData("let a = 5; let f = function me() { return me ? a : 0; }; a = 6; return f();", "6")]
    [InlineData("let f = function me(a = me) { return a === f; }; return f();", "true")]
    [InlineData("let f = function me() { return () => me; }; return f()() === f;", "true")]
    [InlineData("return (function a() { return (function b() { return typeof a + typeof b; })(); })();", "functionfunction")]
    [InlineData("let f = function me() { return eval('typeof me'); }; return f();", "function")]
    [InlineData("let f = function me() { with ({}) { return typeof me; } }; return f();", "function")]
    public void A_Function_Expression_Refers_To_Itself(string body, string expected)
        => AssertInEveryKind(body, expected);

    [Theory]
    // An argument, an element, a property, an operand and a default value, beside a suspension and without one.
    [InlineData("return [3].map(function me(n) { return n ? n + me(n - 1) : 0; })[0];", "6")]
    [InlineData("return ((a, f) => f(2))((#), function me(n) { return n ? n + me(n - 1) : 0; });", "3")]
    [InlineData("return [(#), function me() { return typeof me; }][1]();", "function")]
    [InlineData("return { f: function me() { return typeof me; } }.f();", "function")]
    [InlineData("return `${(function me() { return typeof me; })()}`;", "function")]
    [InlineData("let f = null || function me() { return typeof me; }; return f();", "function")]
    [InlineData("let f = (#) ? 0 : function me() { return typeof me; }; return typeof f === 'function' ? f() : 'function';", "function")]
    [InlineData("let { f = function me() { return typeof me; } } = {}; return f();", "function")]
    [InlineData("let [f = function me() { return typeof me; }] = []; return f();", "function")]
    [InlineData("let t; try { #; throw 1; } catch (e) { t = function me() { return typeof me + e; }; } finally { t = t(); } return t;", "function1")]
    public void Wherever_The_Expression_Stands(string body, string expected)
        => AssertInEveryKind(body, expected);

    [Theory]
    // Each evaluation of the expression binds the name to the function it made.
    [InlineData("let r = []; for (var i = 0; i < 3; i++) { r.push(function me() { return me; }); } return r.map(f => f() === f).join();", "true,true,true")]
    [InlineData("let r = []; for (var i = 0; i < 3; i++) { r.push(function me() { return me; }); #; } return r.map(f => f() === f).join();", "true,true,true")]
    [InlineData("let r = ''; for (const k of [1, 2]) { r += (function me(n) { return n ? me(n - 1) + k : ''; })(2); #; } return r;", "1122")]
    [InlineData("let make = () => function me() { return me; }; let f = make(), g = make(); return f() === f && g() === g && f !== g;", "true")]
    public void Each_Evaluation_Has_Its_Own_Name_Binding(string body, string expected)
        => AssertInEveryKind(body, expected);

    [Theory]
    [InlineData("let f = function* me(n) { if (n) yield* me(n - 1); yield n; }; return [...f(3)].join();", "0,1,2,3")]
    [InlineData("let s; let f = async function me() { s = me === f; }; f(); return s;", "true")]
    [InlineData("let s; let f = async function* me() { s = me === f; yield 1; }; f().next(); return s;", "true")]
    [InlineData("'use strict'; let f = function* me() { yield me === f; }; return f().next().value;", "true")]
    [InlineData("'use strict'; let s; let f = async function me() { s = me === f; }; f(); return s;", "true")]
    [InlineData("'use strict'; let s; let f = async function* me() { s = me === f; yield 1; }; f().next(); return s;", "true")]
    [InlineData("let C = class K { m() { return K === C; } static s() { return typeof K; } }; return new C().m() + C.s();", "truefunction")]
    public void So_Do_Generator_Async_And_Class_Expressions(string body, string expected)
        => AssertInEveryKind(body, expected);

    [Theory]
    // The name stays read-only, silently in sloppy code, and the function's own name is untouched.
    [InlineData("let f = function me() { me = 3; return typeof me; }; return f();", "function")]
    [InlineData("let f = function me() { 'use strict'; try { me = 3; } catch (e) { return e.name; } }; return f();", "TypeError")]
    [InlineData("let f = function me() { return me.name; }; return f();", "me")]
    [InlineData("let f = function me() { }; return typeof me;", "undefined")]
    public void The_Name_Is_Read_Only_And_The_Functions(string body, string expected)
        => AssertInEveryKind(body, expected);
}
