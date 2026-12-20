using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// <c>++</c> and <c>--</c> on <c>arguments</c> where no reference to it stands before them in the function (ECMA-262 13.4.2 to
/// 13.4.5). The step missed the function's binding: it threw a ReferenceError, or stepped a global of that name.
/// </summary>
public class ArgumentsFirstUseUpdateTests
{
    private static string Run(string source)
    {
        using var context = new JSContext();
        return context.Eval(source).ToString();
    }

    // The arguments object is no number, so a step of it gives NaN, and no global of the name may appear.
    private const string Shown = "[typeof r, r, typeof arguments, arguments, typeof globalThis.arguments].join()";
    private const string Stepped = "number,NaN,number,NaN,undefined";

    [Theory]
    [InlineData("arguments++")]
    [InlineData("++arguments")]
    [InlineData("arguments--")]
    [InlineData("--arguments")]
    [InlineData("(arguments)++")]
    public void The_First_Use_Of_Arguments_May_Be_An_Update(string update)
    {
        // One context for the row: a global a step leaves fails the case that left it.
        using var context = new JSContext();
        string[] bodies =
        [
            $"var r = {update}; return {Shown};",
            $"var r; {{ let z = 1; {{ r = {update}; }} }} return {Shown};",
            $"for (var r = NaN, i = 0; i < 2; i++, {update}); return {Shown};",
            // In an arrow, a nested one, and an arrow's parameter list.
            $"var r = (() => {update})(); return {Shown};",
            $"var r = (() => (() => {update})())(); return {Shown};",
            $"var r = ((p = {update}) => p)(); return {Shown};",
            $"return (() => {{ var r = {update}; return {Shown}; }})();",
            // Beside a direct eval, before and after it, and in its code.
            $"eval(''); var r = {update}; return {Shown};",
            $"var r = {update}; eval(''); return {Shown};",
            $"var r = (() => {{ eval(''); return {update}; }})(); return {Shown};",
            $"var r = eval('{update}'); return {Shown};",
            // Under a `with` whose object has no such property.
            $"var r; with ({{}}) {{ r = {update}; }} return {Shown};",
            $"var r; with ({{}}) {{ r = (() => {update})(); }} return {Shown};",
            $"var r = (() => {{ with ({{}}) {{ return {update}; }} }})(); return {Shown};"
        ];

        foreach (var body in bodies)
        {
            Assert.Equal(Stepped, context.Eval($"(function () {{ {body} }})(7, 8)").ToString());
            Assert.Equal(Stepped, context.Eval($"(function (a, b = 1) {{ {body} }})(7, 8)").ToString());
            Assert.Equal(Stepped, context.Eval($"({{ m() {{ {body} }} }}).m(7)").ToString());
            Assert.Equal(Stepped, context.Eval($"({{ get m() {{ {body} }} }}).m").ToString());
            Assert.Equal(Stepped, context.Eval($"(function* () {{ {body} }})(7).next().value").ToString());
            Assert.Equal(Stepped, context.Eval($"({{ *m() {{ {body} }} }}).m(7).next().value").ToString());
        }

        // In the function's own parameter list.
        Assert.Equal(Stepped, context.Eval($"(function (r = {update}) {{ return {Shown}; }})()").ToString());
        Assert.Equal(Stepped, context.Eval($"(function (r = (() => {update})()) {{ return {Shown}; }})()").ToString());
    }

    [Theory]
    // Each step takes the value the one before it left: the object's valueOf gives the first.
    [InlineData("(function () { var r = [arguments++, arguments++, ++arguments]; return r.join(); })()", "3,4,6")]
    [InlineData("(function () { var f = () => --arguments; return [f(), f(), arguments].join(); })()", "2,1,1")]
    // A `with` object's own property is stepped, and the function's binding is not.
    [InlineData("(function () { var w = { arguments: 8 }; with (w) { arguments++; } return [w.arguments, typeof arguments].join(); })()", "9,object")]
    // A step that does not run leaves the object, and a parameter or a lexical binding of the name is stepped itself.
    [InlineData("(function () { if (false) arguments++; return arguments.length; })(1, 2)", "2")]
    [InlineData("(function (arguments) { arguments++; return arguments; })(8)", "9")]
    [InlineData("(function () { var r; { let arguments = 8; r = ++arguments; } return [r, typeof arguments].join(); })()", "9,object")]
    // The step leaves the function's parameters, and an enclosing function's object.
    [InlineData("(function (a) { arguments++; return a; })(8)", "8")]
    [InlineData("(function () { (function () { arguments++; })(); return arguments.length; })(1, 2)", "2")]
    // Outside a function the name is a global's.
    [InlineData("var arguments = 8; (() => arguments++)(); ++arguments", "10")]
    [InlineData("try { (() => arguments++)(); } catch (e) { e.name; }", "ReferenceError")]
    public void An_Update_Of_Arguments_Steps_The_Binding_The_Name_Resolves_To(string source, string expected)
        => Assert.Equal(expected, Run("Object.defineProperty(Object.prototype, 'valueOf', { value() { return 3; } }); " + source));

    [Theory]
    [InlineData("arguments++")]
    [InlineData("++arguments")]
    [InlineData("arguments--")]
    [InlineData("--arguments")]
    public void Strict_Code_Reports_Its_Early_Error(string update)
    {
        string[] sources =
        [
            $"(function () {{ 'use strict'; {update}; }})",
            $"(function () {{ 'use strict'; () => {update}; }})",
            $"(function* () {{ 'use strict'; {update}; }})",
            $"(class {{ m() {{ {update}; }} }})"
        ];

        foreach (var source in sources)
            Assert.Equal("SyntaxError", Run($"try {{ (0, eval)(\"{source}\"); }} catch (e) {{ e.name; }}"));
    }
}
