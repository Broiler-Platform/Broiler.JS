using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A block's <c>function arguments() {}</c> in an arrow, and a direct eval in an arrow inside it. The arrow has no arguments object:
/// the function around it has. Once the block runs, the arrow has a variable of the name, which the block's function is (ECMA-262
/// B.3.2.1), and an eval inside sees it. Until then the name is the outer one.
/// </summary>
public class ArrowBlockFunctionArgumentsEvalTests
{
    private const string Block = " { function arguments() {} } ";

    [Theory]
    // Before the block and after it.
    [InlineData("const h = () => { const g = () => eval('typeof arguments'); const b = g(); BLOCK return b + ':' + g(); }; return h();", "object:function")]
    [InlineData("const h = () => { const g = () => eval('typeof arguments'); const b = g(); BLOCK return b + ':' + g(); }; BLOCK return h();", "function:function")]
    [InlineData("const h = () => { const g = () => eval('typeof arguments'); return g(); }; BLOCK return h();", "function")]
    [InlineData("const h = () => { const g = () => eval('typeof arguments'); if (false) BLOCK return g(); }; return h();", "object")]
    // Where the arrow has returned, and through more arrows, evals and a loop.
    [InlineData("const make = () => { BLOCK return () => eval('typeof arguments'); }; return make()();", "function")]
    [InlineData("const h = () => { BLOCK return (() => (() => eval('typeof arguments'))())(); }; return h();", "function")]
    [InlineData("const h = () => { BLOCK return (() => eval(\"eval('typeof arguments')\"))(); }; return h();", "function")]
    [InlineData("const h = () => { BLOCK return (() => eval('(() => typeof arguments)()'))(); }; return h();", "function")]
    [InlineData("const h = () => { let r = ''; for (let i = 0; i < 2; i++) { r += (() => eval('typeof arguments'))(); BLOCK } return r; }; return h();", "objectfunction")]
    [InlineData("const h = (a = eval('1')) => { BLOCK return (() => eval('typeof arguments'))(); }; return h();", "function")]
    // Writes and `delete`: the arrow's variable where it is one, the outer one where not.
    [InlineData("const h = () => { BLOCK (() => eval('arguments = 5'))(); return typeof arguments; }; return h() + ':' + typeof arguments;", "number:object")]
    [InlineData("const h = () => { (() => eval('arguments = 5'))(); BLOCK return typeof arguments; }; return h() + ':' + typeof arguments;", "function:number")]
    [InlineData("const h = () => { BLOCK (() => eval('arguments++'))(); return String(arguments); }; return h() + ':' + typeof arguments;", "NaN:object")]
    [InlineData("const h = () => { BLOCK (() => eval('[arguments] = [6]'))(); return arguments; }; return h() + ':' + typeof arguments;", "6:object")]
    [InlineData("const h = () => { BLOCK return (() => eval('delete arguments') + ':' + typeof arguments)(); }; return h() + ':' + typeof arguments;", "true:object:object")]
    // What lies between the eval and the arrow comes first.
    [InlineData("const h = () => { BLOCK return (() => { let arguments = 'l'; return eval('arguments'); })(); }; return h();", "l")]
    [InlineData("const h = () => { BLOCK return (() => { with ({ arguments: 'w' }) return eval('arguments'); })(); }; return h();", "w")]
    [InlineData("const h = () => { BLOCK return (() => { eval('var arguments = 1'); return eval('arguments'); })() + typeof arguments; }; return h();", "1function")]
    [InlineData("const h = () => { BLOCK return eval('(function () { return typeof arguments })()'); }; return h();", "object")]
    public void The_Eval_Sees_The_Arrows_Variable(string body, string expected)
    {
        var code = body.Replace("BLOCK", Block);
        foreach (var function in new[] { $"(function () {{ {code} }})(7)", $"(function (a = 1) {{ {code} }})(7)", $"({{ m() {{ {code} }} }}).m(7)" })
        {
            using var context = new JSContext();
            Assert.Equal(expected, context.Eval(function).ToString());
        }
    }
}
