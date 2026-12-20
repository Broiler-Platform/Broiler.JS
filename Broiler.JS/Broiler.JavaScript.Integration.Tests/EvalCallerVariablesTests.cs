using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// Which functions see the variables of the function that ran a direct eval (ECMA-262 9.1, 19.2.1.1): those the eval code
/// creates, a class's constructor and field initializers among them, and not those written elsewhere that they call. In a
/// context with the default options and in a script host's.
/// </summary>
public class EvalCallerVariablesTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            context.Eval("var result; function out(value) { result = value; }");
            var value = context.Eval(source);
            var result = context.Eval("result");
            Assert.Equal(expected, (result.IsUndefined ? value : result).ToString());
        }
    }

    [Theory]
    [InlineData("(class { x = b })")]
    [InlineData("(class { constructor() { this.x = b; } })")]
    [InlineData("(class { constructor(a = b) { this.x = a; } })")]
    [InlineData("(class extends Array { x = b })")]
    [InlineData("(class extends Object { constructor() { super(); this.x = b; } })")]
    [InlineData("(class { #y = b; get x() { return this.#y; } })")]
    [InlineData("(class { #y() { return b; } x = this.#y(); })")]
    [InlineData("(class { ['x'] = b })")]
    [InlineData("(class { f = () => b; get x() { return this.f(); } })")]
    [InlineData("(class { x = eval('b') })")]
    [InlineData("eval('(class { x = b })')")]
    [InlineData("'use strict'; (class { x = b })")]
    [InlineData("(class D extends (class C { x = b }) { })")]
    [InlineData("(class D extends (class C { x = b }) { y = 1 })")]
    public void A_Class_Eval_Code_Creates_Constructs_With_The_Callers_Variables(string source)
    {
        var code = System.Text.Json.JsonSerializer.Serialize(source);
        Check("5", $"(function () {{ var b = 5; return new (eval({code})); }})().x");
        Check("5", $"new ((function () {{ let b = 5; return eval({code}); }})())().x");
        Check("5", $"new (class extends (function (b) {{ return eval({code}); }})(5) {{ }})().x");
        Check("5", $"Reflect.construct((function () {{ 'use strict'; const b = 5; return eval({code}); }})(), []).x");
    }

    [Fact]
    public void A_Field_Initializer_Writes_The_Callers_Variable()
        => Check("5,6,7", "(function () { var b = 5, C = eval('(class { x = b++ })'); return [new C().x, new C().x, b].join(); })()");

    // Each names b, which no scope around it declares, and is run by a function that eval code created.
    [Theory]
    [InlineData("function look() { return typeof b; }", "look()")]
    [InlineData("var look = () => typeof b;", "look()")]
    [InlineData("function look() { return (() => typeof b)(); }", "look()")]
    [InlineData("function look() { return eval('typeof b'); }", "look()")]
    [InlineData("function look() { return eval('(function () { return typeof b; })'); }", "look()()")]
    [InlineData("function* look() { yield typeof b; }", "[...look()][0]")]
    [InlineData("var steps = (function* () { yield typeof b; })();", "(([x]) => x)(steps)")]
    [InlineData("class L { constructor() { this.t = typeof b; } }", "new L().t")]
    [InlineData("class L { t = typeof b }", "new L().t")]
    [InlineData("class L { t = typeof b } class M extends L { }", "new M().t")]
    [InlineData("function L() { this.t = typeof b; }", "new L().t")]
    [InlineData("var o = { get t() { return typeof b; } };", "o.t")]
    [InlineData("var o = { toString() { return typeof b; } };", "`${o}`")]
    [InlineData("var o = { toJSON() { return typeof b; } };", "JSON.parse(JSON.stringify(o))")]
    [InlineData("function look() { return typeof b; }", "[1].map(look)[0]")]
    [InlineData("function look() { return typeof b; }", "look.call()")]
    [InlineData("function look() { return typeof b; }", "look.bind()()")]
    [InlineData("function look() { return typeof b; }", "new Proxy(look, {})()")]
    [InlineData("", "(0, eval)('typeof b')")]
    [InlineData("", "eval?.('typeof b')")]
    [InlineData("", "Function('return typeof b')()")]
    [InlineData("", "new (function* () { }).constructor('yield typeof b')().next().value")]
    public void A_Function_Written_Elsewhere_Does_Not_See_Them(string declaration, string use)
    {
        // The caller's own variable is still there after the call.
        foreach (var function in new[] { "(function () { RETURN })", "(() => { RETURN })", "({ m() { RETURN } }).m" })
            Check("undefined,5", Program(function, "()"));

        Check("undefined,5", Program("(function* () { yield; RETURN })", "()", "(i => (i.next(), i.next().value))"));
        Check("undefined,5", Program("(async function () { await 0; RETURN })", "().then(out)"));
        Check("undefined,5", Program("(async () => { RETURN })", "().then(out)"));
        Check("undefined,5", Program("(class { static m() { RETURN } }).m", "()"));

        string Program(string function, string call, string wrap = "")
        {
            var code = System.Text.Json.JsonSerializer.Serialize(function.Replace("RETURN", $"return {use} + ',' + b;"));
            return $"{declaration} {wrap}((function () {{ var b = 5; return eval({code}); }})(){call})";
        }
    }

    [Theory]
    [InlineData("(function () { var b = 5; return eval('Function(\"return typeof b\")'); })()()", "undefined")]
    [InlineData("(function () { var b = 5; return eval('(function () { return Function(\"return typeof b\"); })()'); })()()", "undefined")]
    [InlineData("(function () { var b = 5; return eval('new (function* () { }).constructor(\"yield typeof b\")'); })()().next().value", "undefined")]
    [InlineData("(function () { var b = 5; return eval('new (async function () { }).constructor(\"return typeof b\")'); })()().then(out)", "undefined")]
    [InlineData("(function () { return eval('var f = Function(\"return 1\"), w = 2; f() + w'); })()", "3")]
    // A private name is out of the constructor's reach too.
    [InlineData("new (class { #p = 1; m() { return eval('try { Function(\"o\", \"return o.#p\"); } catch (e) { e.name; }'); } })().m()", "SyntaxError")]
    public void A_Function_Eval_Code_Makes_With_A_Constructor_Is_In_The_Global_Scope(string source, string expected)
        => Check(expected, source);

    // What runs a function the eval created, from inside another one, gives it its own variables.
    [Theory]
    [InlineData("[1].map(() => b)[0]")]
    [InlineData("JSON.stringify({ toJSON() { return b; } })")]
    [InlineData("JSON.parse('1', () => b)")]
    [InlineData("({ get g() { return b; } }).g")]
    [InlineData("`${{ toString() { return b; } }}`")]
    [InlineData("[...(function* () { yield b; })()][0]")]
    [InlineData("new (class { x = b })().x")]
    [InlineData("'x'.replace('x', () => b)")]
    [InlineData("new Proxy({}, { get() { return b; } }).g")]
    public void A_Native_Function_Between_Two_Eval_Created_Ones_Keeps_Them(string use)
        => Check("5", $"(function () {{ var b = 5; return eval({System.Text.Json.JsonSerializer.Serialize($"(function () {{ return {use}; }})")}); }})()()");

    // A function beside the eval is a closure over the variable the eval introduced, whoever calls it later.
    [Theory]
    [InlineData("(function () { return g(); })")]
    [InlineData("(() => g())")]
    [InlineData("(class { static m() { return g(); } }).m")]
    public void A_Function_Beside_The_Eval_Keeps_A_Variable_The_Eval_Introduced(string source)
        => Check("1", $"(function () {{ eval('var v = 1'); function g() {{ return v; }} return eval({System.Text.Json.JsonSerializer.Serialize(source)}); }})()()");

    [Fact]
    public void Two_Callers_Variables_Stay_Apart()
        => Check("1,2,1", "var one = (function (b) { return eval('(f => [b, f ? f() : 0, b].join())'); })(1); one((function (b) { return eval('(() => b)'); })(2))");

    [Fact]
    public void A_ToJSON_Method_Gets_Its_Receiver_As_A_Call_Does()
        => Check("\"object\"", "BigInt.prototype.toJSON = function () { return typeof this; }; JSON.stringify(1n)");
}
