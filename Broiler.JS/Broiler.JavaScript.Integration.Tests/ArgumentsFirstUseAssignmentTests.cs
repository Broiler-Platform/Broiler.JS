using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// An assignment to <c>arguments</c>, plain, compound, logical or destructuring, where no reference to it stands before the
/// assignment in the function (ECMA-262 13.15.2 and 13.15.5). In an arrow function, and as a destructuring target anywhere,
/// it missed the function's binding: it wrote a global of that name, or threw a ReferenceError.
/// </summary>
public class ArgumentsFirstUseAssignmentTests
{
    // What the function's binding holds, and that no global of the name appeared.
    private const string Shown = "[typeof arguments, String(arguments), typeof globalThis.arguments].join()";

    [Theory]
    [InlineData("arguments = 1", "number,1")]
    [InlineData("(arguments) = 1", "number,1")]
    [InlineData("arguments += 1", "string,[object Arguments]1")]
    [InlineData("arguments -= 1", "number,NaN")]
    [InlineData("arguments &&= 1", "number,1")]
    [InlineData("arguments ||= 1", "object,[object Arguments]")]
    [InlineData("arguments ??= 1", "object,[object Arguments]")]
    [InlineData("[arguments] = [1]", "number,1")]
    [InlineData("[arguments = 1] = []", "number,1")]
    [InlineData("[[arguments]] = [[1]]", "number,1")]
    [InlineData("[...arguments] = [1, 2]", "object,1,2")]
    [InlineData("[arguments, arguments] = [1, 2]", "number,2")]
    [InlineData("({ arguments } = { arguments: 1 })", "number,1")]
    [InlineData("({ arguments = 1 } = {})", "number,1")]
    [InlineData("({ a: arguments } = { a: 1 })", "number,1")]
    [InlineData("({ ...arguments } = { a: 1 })", "object,[object Object]")]
    public void The_First_Use_Of_Arguments_May_Be_An_Assignment(string write, string held)
    {
        // One context for the row: a global a write leaves fails the case that left it.
        using var context = new JSContext();
        var expected = held + ",undefined";
        // An array pattern in a parameter's initializer compiles to invalid code whatever it names, so it is left out there.
        var inParameters = write.StartsWith('[') ? "0" : $"({write})";
        string[] bodies =
        [
            $"{write}; return {Shown};",
            $"{{ let z = 1; {{ ({write}); }} }} return {Shown};",
            // In an arrow, a nested one, and an arrow's parameter list.
            $"(() => ({write}))(); return {Shown};",
            $"(() => (() => ({write}))())(); return {Shown};",
            $"((p = {inParameters}) => {{ if (p === 0) ({write}); }})(); return {Shown};",
            $"return (() => {{ ({write}); return {Shown}; }})();",
            // Beside a direct eval, before and after it.
            $"eval(''); (() => ({write}))(); return {Shown};",
            $"(() => ({write}))(); eval(''); return {Shown};",
            $"(() => {{ eval(''); ({write}); }})(); return {Shown};",
            // Under a `with` whose object has no such property.
            $"with ({{}}) {{ (() => ({write}))(); }} return {Shown};",
            $"(() => {{ with ({{}}) {{ ({write}); }} }})(); return {Shown};"
        ];

        foreach (var body in bodies)
        {
            Assert.Equal(expected, context.Eval($"(function () {{ {body} }})(7, 8)").ToString());
            Assert.Equal(expected, context.Eval($"({{ m(a, b = 1) {{ {body} }} }}).m(7)").ToString());
            Assert.Equal(expected, context.Eval($"(function* () {{ {body} }})(7).next().value").ToString());
        }

        // In the function's own parameter list.
        if (!write.StartsWith('['))
            Assert.Equal(expected, context.Eval($"(function (a = ({write})) {{ return {Shown}; }})()").ToString());
        Assert.Equal(expected, context.Eval($"(function (a = (() => ({write}))()) {{ return {Shown}; }})()").ToString());
    }

    [Theory]
    [InlineData("for (arguments of [1, 2]);", "number,2")]
    [InlineData("for (arguments in { k: 1 });", "string,k")]
    [InlineData("for ([arguments] of [[1]]);", "number,1")]
    [InlineData("for ({ a: arguments } of [{ a: 1 }]);", "number,1")]
    public void The_First_Use_Of_Arguments_May_Be_A_Loop_Head(string loop, string held)
    {
        using var context = new JSContext();
        var expected = held + ",undefined";
        Assert.Equal(expected, context.Eval($"(function () {{ {loop} return {Shown}; }})(7)").ToString());
        Assert.Equal(expected, context.Eval($"(function () {{ (() => {{ {loop} }})(); return {Shown}; }})(7)").ToString());
        Assert.Equal(expected, context.Eval($"(function* () {{ {loop} return {Shown}; }})(7).next().value").ToString());
    }

    [Theory]
    // A `with` object's own property is written, and the function's binding is not.
    [InlineData("(function () { var w = { arguments: 8 }; with (w) { (() => arguments = 9)(); } return [w.arguments, typeof arguments].join(); })()", "9,object")]
    // A parameter or a lexical binding of the name is written itself, in an arrow's own list too.
    [InlineData("(function () { return ((arguments) => { [arguments] = [9]; return arguments; })(8) + ',' + typeof arguments; })()", "9,object")]
    [InlineData("(function () { var r; { let arguments = 8; (() => { [arguments] = [9]; })(); r = arguments; } return [r, typeof arguments].join(); })()", "9,object")]
    // The write leaves the function's parameters, and an enclosing function's object.
    [InlineData("(function (a) { (() => arguments = 9)(); return a; })(8)", "8")]
    [InlineData("(function () { (function () { [arguments] = [9]; })(); return arguments.length; })(1, 2)", "2")]
    // An arrow that outlives its call writes the binding its call made.
    [InlineData("(function () { return [v => arguments = v, () => arguments]; })().reduce((set, get) => { set(9); return get(); })", "9")]
    // Outside a function the name is a global's.
    [InlineData("(() => { [arguments] = [9]; })(); globalThis.arguments", "9")]
    public void An_Assignment_To_Arguments_Writes_The_Binding_The_Name_Resolves_To(string source, string expected)
    {
        using var context = new JSContext();
        Assert.Equal(expected, context.Eval(source).ToString());
    }

    [Theory]
    [InlineData("arguments = 1")]
    [InlineData("arguments += 1")]
    [InlineData("arguments &&= 1")]
    [InlineData("[arguments] = [1]")]
    [InlineData("({ arguments } = {})")]
    public void Strict_Code_Reports_Its_Early_Error(string write)
    {
        using var context = new JSContext();
        foreach (var source in new[] { $"(function () {{ 'use strict'; {write}; }})", $"(function () {{ 'use strict'; () => {{ {write}; }}; }})", $"(class {{ m() {{ {write}; }} }})" })
            Assert.Equal("SyntaxError", context.Eval($"try {{ (0, eval)(\"{source}\"); }} catch (e) {{ e.name; }}").ToString());
    }
}
