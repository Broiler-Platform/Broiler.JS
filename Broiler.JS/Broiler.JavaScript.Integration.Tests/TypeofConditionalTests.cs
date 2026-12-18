using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

// A conditional whose test compares `typeof` with a string is compiled to a test of the operand, not to a comparison of
// strings. These cases hold that test to what `typeof` gives. With "object" it was false for null and evaluated its operand
// twice.
public class TypeofConditionalTests
{
    private static string Eval(string code)
    {
        using var ctx = new JSContext();
        return ctx.Eval(code).ToString();
    }

    [Theory]
    [InlineData("null", "object")]
    [InlineData("({})", "object")]
    [InlineData("[]", "object")]
    [InlineData("/a/", "object")]
    [InlineData("new Number(1)", "object")]
    [InlineData("new String('s')", "object")]
    [InlineData("Object(Symbol())", "object")]
    [InlineData("new Proxy({}, {})", "object")]
    [InlineData("globalThis", "object")]
    [InlineData("(function () { return arguments })()", "object")]
    [InlineData("(function () {})", "function")]
    [InlineData("(() => 1)", "function")]
    [InlineData("(function* () {})", "function")]
    [InlineData("(async function () {})", "function")]
    [InlineData("(class {})", "function")]
    [InlineData("Object", "function")]
    [InlineData("Math.max", "function")]
    [InlineData("(function () {}).bind(null)", "function")]
    [InlineData("new Proxy(function () {}, {})", "function")]
    [InlineData("1", "number")]
    [InlineData("NaN", "number")]
    [InlineData("'s'", "string")]
    [InlineData("''", "string")]
    [InlineData("true", "boolean")]
    [InlineData("5n", "bigint")]
    [InlineData("Symbol()", "symbol")]
    [InlineData("undefined", "undefined")]
    [InlineData("void 0", "undefined")]
    [InlineData("notDeclared", "undefined")]
    [InlineData("null?.x", "undefined")]
    [InlineData("undefined?.x.y", "undefined")]
    [InlineData("({}).missing", "undefined")]
    public void A_conditionals_typeof_test_agrees_with_typeof(string operand, string type)
    {
        Assert.Equal(type, Eval($"typeof {operand}"));

        string[] names = ["object", "function", "number", "string", "boolean", "bigint", "symbol", "undefined", "Object", ""];
        foreach (var name in names)
        {
            var same = name == type ? "a" : "b";
            var other = name == type ? "b" : "a";
            Assert.Equal(same, Eval($"typeof {operand} === '{name}' ? 'a' : 'b'"));
            Assert.Equal(same, Eval($"typeof {operand} == '{name}' ? 'a' : 'b'"));
            Assert.Equal(other, Eval($"typeof {operand} !== '{name}' ? 'a' : 'b'"));
            Assert.Equal(other, Eval($"typeof {operand} != '{name}' ? 'a' : 'b'"));
        }
    }

    [Theory]
    [InlineData("null", "a,b,a,b")]
    [InlineData("{}", "a,b,a,b")]
    [InlineData("[]", "a,b,a,b")]
    [InlineData("function () {}", "b,a,b,a")]
    [InlineData("undefined", "b,a,b,a")]
    [InlineData("1", "b,a,b,a")]
    public void A_variable_and_a_parameter_are_tested_by_their_value(string value, string expected)
    {
        const string tests = "[typeof v === 'object' ? 'a' : 'b', typeof v !== 'object' ? 'a' : 'b', "
            + "typeof v == 'object' ? 'a' : 'b', typeof v != 'object' ? 'a' : 'b'].join()";
        Assert.Equal(expected, Eval($"var v = {value}; {tests}"));
        Assert.Equal(expected, Eval($"(function (v) {{ return {tests} }})({value})"));
        Assert.Equal(expected, Eval($"(function () {{ let v = {value}; return (() => {tests})() }})()"));
    }

    // The head of a `for` is lowered on its own path.
    [Theory]
    [InlineData("null", "===", "a")]
    [InlineData("null", "==", "a")]
    [InlineData("null", "!==", "b")]
    [InlineData("null", "!=", "b")]
    [InlineData("{}", "===", "a")]
    [InlineData("[]", "===", "a")]
    [InlineData("function () {}", "===", "b")]
    [InlineData("function () {}", "!==", "a")]
    public void The_head_of_a_for_tests_as_any_other_expression(string value, string @operator, string expected)
    {
        var conditional = $"typeof v {@operator} 'object' ? 'a' : 'b'";
        Assert.Equal(expected, Eval($"var v = {value}, r; for (r = {conditional}; false;) {{}} r"));
        Assert.Equal(expected, Eval($"var v = {value}, r; for (let x = {conditional}, n = 0; n < 1; n++) r = x; r"));
        Assert.Equal(expected, Eval($"var v = {value}, r = 'b'; for (; typeof v {@operator} 'object' ? r === 'b' : false;) r = 'a'; r"));
        Assert.Equal(expected, Eval($"var v = {value}, r; for (var n = 0; n < 1; n++, r = {conditional}) {{}} r"));
        Assert.Equal(expected, Eval($"var v = {value}, r; for (var x of [{conditional}]) r = x; r"));
    }

    [Theory]
    [InlineData("object")]
    [InlineData("function")]
    [InlineData("number")]
    [InlineData("string")]
    [InlineData("symbol")]
    [InlineData("undefined")]
    [InlineData("boolean")]
    public void The_operand_is_evaluated_once(string name)
    {
        foreach (var value in new[] { "null", "{}", "function () {}", "1", "undefined" })
            Assert.Equal("1", Eval($"var n = 0, v = {value}; function f() {{ n++; return v }} typeof f() === '{name}' ? 0 : 0; n"));

        Assert.Equal("1", Eval($"var i = 0; typeof i++ !== '{name}' ? 0 : 0; i"));
        Assert.Equal("1", Eval($"function* g() {{ typeof (yield 1) === '{name}' ? 0 : 0 }} Array.from(g()).length"));
    }

    [Fact]
    public void An_error_the_operand_throws_is_not_hidden()
    {
        Assert.Equal("ReferenceError", Eval("try { typeof t === 'object' ? 0 : 0; let t } catch (e) { e.name }"));
        Assert.Equal("ReferenceError", Eval("try { typeof notDeclared.x === 'object' ? 0 : 0 } catch (e) { e.name }"));
    }
}
