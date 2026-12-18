using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The binding a name resolves to inside a <c>with</c> statement (ECMA-262 9.1.1.2, 14.3.2.1 and 14.11), in a context with the
/// default options and in a script host's.
/// </summary>
public class WithNameResolutionTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            Assert.Equal(expected, context.Eval(source).ToString());
        }
    }

    [Theory]
    // The initializer writes a property of the with object; the declaration stores into the variable.
    [InlineData("x++", "20,x,21")]
    [InlineData("++x", "21,x,21")]
    [InlineData("(x = 5)", "5,x,5")]
    [InlineData("(x += 5)", "25,x,25")]
    [InlineData("(x &&= 5)", "5,x,5")]
    [InlineData("(x = 5, x + 1)", "6,x,5")]
    [InlineData("[x] = [5]", "5,x,5")]
    [InlineData("typeof (x = 5)", "number,x,5")]
    [InlineData("f(x++)", "40,x,21")]
    [InlineData("x-- + x--", "39,x,18")]
    [InlineData("y++", "1,x,20")]
    [InlineData("m()", "20,x,20")]
    // It writes none.
    [InlineData("x", "20,x,20")]
    [InlineData("(o.x++, 3)", "3,x,21")]
    public void A_Var_Initializer_In_A_With_Stores_Into_The_Variable(string initializer, string expected)
    {
        const string Declarations = "var o = { x: 20 }, p = { y: 1, m() { return o.x; } }; function f(v) { return v * 2; } ";
        const string Result = " [a, Object.keys(o), o.x].join()";

        Check(expected, $"(function () {{ {Declarations} with (p) with (o) {{ var a = {initializer}; }} return {Result}; }})()");
        Check(expected, $"(function () {{ {Declarations} with (o) with (p) {{ var a = {initializer}; }} return {Result}; }})()");
        Check(expected, $"(function () {{ {Declarations} with (p) with (o) {{ for (var a = {initializer}; ;) break; }} return {Result}; }})()");
        Check(expected, $"{Declarations} with (p) with (o) {{ var a = {initializer}; }} {Result}");
    }

    [Theory]
    // The object has a property of the declared name: the reference is resolved to it before the initializer runs.
    [InlineData("(function () { var o = { x: 20, a: 1 }; with (o) { var a = x++; } return [typeof a, o.a, o.x].join(); })()", "undefined,20,21")]
    [InlineData("(function () { var o = { x: 20, a: 1 }, p = { x: 30 }; with (o) with (p) { var a = x++; } return [typeof a, o.a, o.x, p.x, Object.keys(p)].join(); })()", "undefined,30,20,31,x")]
    // The object has it and @@unscopables blocks it.
    [InlineData("(function () { var o = { x: 20, a: 1, [Symbol.unscopables]: { a: true } }; with (o) { var a = x++; } return [a, o.a, o.x].join(); })()", "20,1,21")]
    [InlineData("(function () { var o = { x: 20, [Symbol.unscopables]: { x: true } }, x = 3; with (o) { var a = x++; } return [a, x, o.x, Object.keys(o)].join(); })()", "3,4,20,x")]
    // Each declarator keeps its own reference.
    [InlineData("(function () { var o = { x: 20 }, p = { y: 1 }; with (p) with (o) { var a = x++, b = y++, c = (x = y); } return [a, b, c, Object.keys(o), Object.keys(p)].join(); })()", "20,1,2,x,y")]
    // The with statement is inside another function's with, and the variable is that inner function's.
    [InlineData("(function () { var o = { x: 20 }; with (o) { return (function () { var a = x++; return [a, Object.keys(o), o.x].join(); })(); } })()", "20,x,21")]
    [InlineData("(function () { var o = { x: 20 }; with (o) { return (function () { with ({ z: 1 }) { var a = x++ + z++; } return [a, Object.keys(o), o.x].join(); })(); } })()", "21,x,21")]
    public void A_Var_Declaration_In_A_With_Keeps_The_Reference_It_Resolved(string source, string expected)
        => Check(expected, source);
}
