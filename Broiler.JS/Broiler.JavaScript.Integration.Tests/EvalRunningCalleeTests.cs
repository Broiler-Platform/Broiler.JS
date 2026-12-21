using System.Text.Json;
using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// What code that a direct eval calls while the eval code still runs sees of the variables around the eval call: nothing, where
/// it is written elsewhere (ECMA-262 9.1, 19.2.1.1, 10.2.3). And where what eval code declares goes past a catch parameter
/// (B.3.4). In a context with the default options and in a script host's.
/// </summary>
public class EvalRunningCalleeTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            Assert.Equal(expected, context.Eval(source).ToString());
        }
    }

    private static string Quote(string code) => JsonSerializer.Serialize(code);

    // Each runs the eval where a variable x, 1, is around the call, and gives what the eval gave and x after it.
    public static TheoryData<string> Callers() =>
    [
        "(function () { var x = 1; return [$, x].join(); })()",
        "(function (x) { return [$, x].join(); })(1)",
        "(function () { 'use strict'; var x = 1; return [$, x].join(); })()",
        "(function () { 'use strict'; { let x = 1; return [$, x].join(); } })()",
        "(() => { const x = 1; return [$, x].join(); })()",
        "(function () { try { throw 1; } catch (x) { return [$, x].join(); } })()",
        "(function () { eval('var x = 1'); return [$, x].join(); })()",
        "(function () { var x = 1; return (function () { return [$, x].join(); })(); })()",
        "[...(function* () { var x = 1; yield [$, x].join(); })()][0]",
        "new (class { constructor() { let x = 1; this.r = [$, x].join(); } })().r",
        "{ let x = 1; [$, x].join(); }",
        "try { throw 1; } catch (x) { [$, x].join(); }",
        "for (let x of [1]) [$, x].join();",
        "(function () { var x = 1; with ({}) { return [$, x].join(); } })()",
    ];

    // Code called in the body of a `with` statement does not see the variables around the statement either.
    [Theory]
    [InlineData("undefined", "function look() { return typeof x; } (function () { var x = 1; with ({}) { return look(); } })()")]
    [InlineData("undefined", "function look() { return typeof x; } { let x = 1; with ({}) { look(); } }")]
    [InlineData("5,101", "var b = 100; function look() { b++; } (function () { var b = 5; with ({}) { look(); return b; } })() + ',' + b")]
    [InlineData("undefined,2", "function look() { return typeof x; } (function () { var x = 1; with ({ y: 2 }) { return [(function () { return look(); })(), y].join(); } })()")]
    [InlineData("undefined", "(function () { var x = 1; with ({}) { return Function('return typeof x')(); } })()")]
    [InlineData("4,4,NaN,NaN", "(function (a) { var r = []; with ({}) { r.push(a, (() => a)()); } with ({}) { r.push(arguments++, arguments); } return r.join(); })(4)")]
    public void Code_Called_In_A_With_Does_Not_See_The_Variables_Around_It(string expected, string source) => Check(expected, source);

    // A script that a host function evaluates while eval code runs is global code.
    [Theory]
    [InlineData("undefined,1,undefined", "(function () { var x = 1; return eval('host(\"typeof x\")') + ',' + x; })() + ',' + typeof x")]
    [InlineData("undefined,1,undefined", "(function () { eval('var x = 1'); return eval('host(\"typeof x\")') + ',' + x; })() + ',' + typeof x")]
    [InlineData("number,1,number", "(function () { var x = 1; return eval('host(\"var x = 6; typeof x\")') + ',' + x; })() + ',' + typeof x")]
    [InlineData("function,1,function", "(function () { var x = 1; return eval('host(\"function zf() {} typeof zf\")') + ',' + x; })() + ',' + typeof zf")]
    public void A_Script_A_Host_Evaluates_From_Eval_Code_Is_Global_Code(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            context[Broiler.JavaScript.Storage.KeyStrings.GetOrCreate("host")] =
                Broiler.JavaScript.Runtime.JSValue.CreateFunction((in Broiler.JavaScript.Runtime.Arguments a) => context.Eval(a.Get1().ToString()), "host");
            Assert.Equal(expected, context.Eval(source).ToString());
        }
    }

    // A function sloppy eval code declares in the global environment is the global object's property for that code too.
    [Theory]
    [InlineData("4,number", "String([eval('function f() { return 3; } f = 4; eval(\"f\")'), typeof f])")]
    [InlineData("7,7,number", "String([eval('function f() { return 3; } eval(\"f = 7; f\") + \",\" + f'), typeof f])")]
    [InlineData("number,number", "function look() { return typeof f; } String([eval('function f() {} f = 4; eval(\"look()\")'), typeof f])")]
    [InlineData("number,1,function", "var r = []; try { throw 1; } catch (x) { eval('function x() {}'); r.push(typeof x, x); } r.push(typeof x); r.join()")]
    public void A_Global_Function_Of_Eval_Code_Is_The_Global_Objects_Property(string expected, string source) => Check(expected, source);

    [Theory]
    [MemberData(nameof(Callers))]
    public void A_Function_Written_Elsewhere_Does_Not_See_The_Variables_Around_The_Eval(string caller)
    {
        foreach (var (body, expected) in new[]
        {
            ("typeof x", "undefined"),
            ("(() => typeof x)()", "undefined"),
            ("eval('typeof x')", "undefined"),
            ("'x' in globalThis", "false"),
            ("Reflect.deleteProperty(globalThis, 'x')", "true"),
        })
        {
            var look = "function remove() { return delete x; } " + $"function look() {{ return {body}; }} class Look {{ f = {body}; }} function* steps() {{ yield {body}; }} ";
            foreach (var call in new[] { "look()", "(() => look())()", "eval('look()')", "[0].map(look)[0]", "new Look().f", "[...steps()][0]" })
                Check($"{expected},1", look + caller.Replace("$", $"eval({Quote(call)})"));

            Check("true,1", look + caller.Replace("$", "eval('remove()')"));
        }
    }

    [Theory]
    [MemberData(nameof(Callers))]
    public void Global_Code_Started_In_Eval_Code_Does_Not_See_Them(string caller)
    {
        foreach (var code in new[]
        {
            "new Function('return typeof x')()",
            "Function('return typeof x')()",
            "(0, eval)('typeof x')",
            "(() => (0, eval)('typeof x'))()",
            "(0, eval)('(function () { return typeof x; })')()",
            "(0, eval)('(class { static f = typeof x; })').f",
        })
        {
            Check("undefined,1", caller.Replace("$", $"eval({Quote(code)})"));
        }
    }

    [Theory]
    [MemberData(nameof(Callers))]
    public void A_Function_Written_Elsewhere_Reads_And_Writes_The_Global_Variable(string caller)
    {
        foreach (var declaration in new[] { "var x = 100;", "let x = 100;" })
        {
            Check("100,1", $"{declaration} function look() {{ return x; }} {caller.Replace("$", "eval('look()')")}");
            Check("101,1", $"{declaration} function look() {{ x++; return x; }} {caller.Replace("$", "eval('look()')")}");
            Check("7,1", $"{declaration} function look() {{ x = 7; return x; }} {caller.Replace("$", "eval('look()')")}");
            Check("false,1", $"{declaration} function look() {{ return delete x; }} {caller.Replace("$", "eval('look()')")}");
        }
    }

    [Theory]
    [InlineData("undefined", "(function () { function g() { return typeof x; } return (function () { var x = 1; return eval('g()'); })(); })()")]
    [InlineData("5,101", "var b = 100; function look() { b++; } (function () { var b = 5; eval('look()'); return b; })() + ',' + b")]
    [InlineData("undefined", "(function () { var v = 1; return eval('(0,eval)(\"(function () { return typeof v; })\")'); })()()")]
    [InlineData("undefined", "(function () { eval('var v = 1'); return eval('(0,eval)(\"(function () { return typeof v; })\")'); })()()")]
    [InlineData("2", "globalThis.v = 1; (function () { var v = 2; eval('globalThis.v = 5'); return v; })()")]
    [InlineData("false", "(function () { var v = 2; return eval('Object.keys(globalThis).includes(\"v\")'); })()")]
    public void The_Variables_Are_In_No_Table_Of_The_Global_Environment(string expected, string source) => Check(expected, source);

    // The functions the eval code creates do see them, while it runs and after, also where native code calls them.
    [Theory]
    [MemberData(nameof(Callers))]
    public void The_Functions_Eval_Code_Creates_See_Them(string caller)
    {
        Check("1,1", caller.Replace("$", $"eval({Quote("(() => x)()")})"));
        Check("1,1", caller.Replace("$", $"eval({Quote("[0].map(() => x)[0]")})"));
        Check("1,1", caller.Replace("$", $"eval({Quote("(function () { return x; })")})()"));
        Check("1,1", caller.Replace("$", $"new (eval({Quote("(class { f = x; })")}))().f"));
        Check("number,1", caller.Replace("$", $"eval({Quote("eval('typeof x')")})"));
    }

    [Theory]
    [InlineData("false", "{ let x = 3; eval('(() => delete x)()'); }")]
    [InlineData("false", "{ let x = 3; eval('delete x'); }")]
    [InlineData("false", "try { throw 3; } catch (x) { eval('(() => delete x)()'); }")]
    [InlineData("3", "{ let x = 3; eval('(() => delete x)()'); x; }")]
    [InlineData("4,undefined", "var r; { let x = 3; eval('(() => { x = 4; })()'); r = x; } [r, typeof x].join()")]
    public void A_Variable_Of_A_Scripts_Block_Is_Not_Deleted(string expected, string source) => Check(expected, source);

    // A function or var that eval code declares goes to the calling function, also where a catch parameter hides its variable.
    [Theory]
    [InlineData("number,function", "var x = 9;", "function x() {}")]
    [InlineData("number,function", "", "function x() {}")]
    [InlineData("number,function", "var x = 9;", "eval('function x() {}')")]
    [InlineData("number,function", "var x = 9;", "var x; eval('function x() {}')")]
    [InlineData("number,function", "var x = 9;", "{ function x() {} }")]
    [InlineData("string,number", "var x = 9;", "var x = 'a'")]
    [InlineData("string,undefined", "", "var x = 'a'")]
    public void A_Declaration_Past_A_Catch_Parameter_Is_The_Functions(string expected, string declaration, string code)
        => Check(expected, $"(function () {{ var r; {declaration} try {{ throw 1; }} catch (x) {{ eval({Quote(code)}); r = typeof x; }} return r + ',' + typeof x; }})()");
}
