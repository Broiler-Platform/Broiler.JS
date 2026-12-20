using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A name a sloppy direct eval introduces in a function is a binding of that function (ECMA-262 19.2.1.3). A property of the
/// global object with that name is another thing, which <c>globalThis.name</c> reads and writes while the function runs.
/// </summary>
public class EvalNameGlobalPropertyTests
{
    private static string Run(string source)
    {
        using var context = new JSContext();
        return context.Eval(source).ToString();
    }

    [Theory]
    [InlineData("globalThis.v = 1; (function () { eval('var v=2'); return globalThis.v; })()", "1")]
    [InlineData("globalThis.v = 1; (function () { eval('var v=2'); globalThis.v = 5; })(); globalThis.v", "5")]
    [InlineData("globalThis.v = 1; (function () { eval('var v=2'); globalThis.v = 5; return v; })()", "2")]
    [InlineData("globalThis.v = 1; (function () { eval('var v=2'); globalThis.v++; globalThis.v += 10; return v + ',' + globalThis.v; })()", "2,12")]
    [InlineData("globalThis.v = 1; (function () { eval('var v=2'); var { v: q } = globalThis; return q + ',' + globalThis['v']; })()", "1,1")]
    [InlineData("globalThis.v = 1; (function () { eval('var v=2'); return Object.assign({}, globalThis).v; })()", "1")]
    [InlineData("globalThis.v = 1; (function () { eval('function v(){}'); return typeof v + ',' + typeof globalThis.v; })()", "function,number")]
    [InlineData("globalThis.v = 1; (function (p = eval('var v=2')) { return v + ',' + globalThis.v; })()", "2,1")]
    [InlineData("globalThis.v = 1; (() => { eval('var v=2'); return v + ',' + globalThis.v; })()", "2,1")]
    [InlineData("globalThis.v = 1; (function* () { eval('var v=2'); yield v + ',' + globalThis.v; })().next().value", "2,1")]
    [InlineData("globalThis.v = 1; (function () { return eval('var v=2; globalThis.v=5; v'); })() + ',' + v", "2,5")]
    [InlineData("globalThis.v = 1; (function () { eval('var v=2'); with (globalThis) { return v; } })()", "1")]
    [InlineData("globalThis.v = function () { return this === globalThis; }; (function () { eval('var v=2'); return globalThis.v(); })()", "true")]
    // No property of the name, and one a write makes.
    [InlineData("(function () { eval('var v=2'); return typeof globalThis.v; })()", "undefined")]
    [InlineData("(function () { eval('var v=2'); globalThis.v = 5; return v + ',' + globalThis.v; })() + ',' + v", "2,5,5")]
    // An accessor runs.
    [InlineData("Object.defineProperty(globalThis, 'v', { get() { return 11; }, set(x) { this.w = x; }, configurable: true }); (function () { eval('var v=2'); globalThis.v = 5; return v + ',' + globalThis.v + ',' + w; })()", "2,11,5")]
    // A script's var is that property.
    [InlineData("var v = 1; (function () { eval('var v=2'); globalThis.v = 5; return v + ',' + globalThis.v; })() + ',' + v", "2,5,5")]
    [InlineData("var v = 1; (function () { eval('var v=2'); v = 7; return v + ',' + globalThis.v; })() + ',' + v", "7,1,1")]
    // A built-in's name.
    [InlineData("(function () { eval('var Symbol=3'); return typeof Symbol + ',' + typeof globalThis.Symbol; })()", "number,function")]
    public void The_Property_Is_Not_The_Evals_Binding(string source, string expected)
        => Assert.Equal(expected, Run(source));

    [Theory]
    // A var or function that indirect eval declares, called from the function, is the global object's.
    [InlineData("(function () { eval('var v=2'); return (0, eval)('var v=8; v') + ',' + v + ',' + globalThis.v; })()", "8,2,8")]
    [InlineData("(function () { eval('var v=2'); (0, eval)('function v(){}'); return typeof v + ',' + typeof globalThis.v; })()", "number,function")]
    [InlineData("globalThis.v = 1; (function () { eval('var v=2'); var r = (0, eval)('v'); (0, eval)('v=8'); return r + ',' + v; })() + ',' + v", "1,2,8")]
    // A closure that indirect eval code calls keeps the scope it was written in.
    [InlineData("globalThis.v = 1; (function () { eval('var v=2'); globalThis.g = () => v; return (0, eval)('g() + \",\" + v'); })()", "2,1")]
    [InlineData("globalThis.v = 1; (function () { globalThis.g = () => { eval('var v=3'); return (0, eval)('v') + v; }; return (0, eval)('g()'); })()", "4")]
    [InlineData("eval('var v=1; var g=()=>v'); (function () { eval('var v=2'); return g() + ',' + v; })()", "1,2")]
    public void A_Global_Var_Of_Eval_Code_Is_The_Property(string source, string expected)
        => Assert.Equal(expected, Run(source));

    [Theory]
    // A function that eval code declares in an if clause is the calling function's, read in the eval code as well.
    [InlineData("(function () { return eval('var b=typeof f; try { throw 5 } catch (f) { if (1) function f(){} } b + typeof f'); })()", "undefinedfunction")]
    [InlineData("(function () { eval('try { throw 5 } catch (f) { if (1) function f(){} }'); return typeof f + ',' + typeof globalThis.f; })()", "function,undefined")]
    [InlineData("(function () { return eval('if (1) function f(){} typeof f') + ',' + typeof globalThis.f; })()", "function,undefined")]
    public void A_Function_Of_Eval_Code_Is_Not_The_Property(string source, string expected)
        => Assert.Equal(expected, Run(source));

    [Theory]
    // A script's lexical binding is no property of the global object.
    [InlineData("let v = 1; globalThis.v = 5; v + ',' + globalThis.v", "1,5")]
    [InlineData("const v = 1; globalThis.v = 5; v + ',' + globalThis.v", "1,5")]
    [InlineData("class v {} globalThis.v = 5; typeof v", "function")]
    [InlineData("let v = 1; (function () { eval('var v=2'); globalThis.v = 5; return v + ',' + globalThis.v; })() + ',' + v", "2,5,1")]
    public void A_Lexical_Binding_Keeps_Its_Value(string source, string expected)
        => Assert.Equal(expected, Run(source));
}
