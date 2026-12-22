using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A catch parameter's pattern holds expressions: its defaults and computed keys. The scans that decide which locals may leave
/// their cells, and which hold only numbers, did not read them, so a variable captured or written only there was lowered as if
/// it were not.
/// </summary>
public class CatchPatternCaptureTests
{
    [Theory]
    // A function declared at the top of a body reads the variable before its initializer runs.
    [InlineData("function g() { try { throw {}; } catch ({ a = x }) { return a; } } var r = g(); var x = 1; x = x + 1; return r;", "undefined")]
    [InlineData("function g() { try { throw {}; } catch ({ a = x + 1 }) { return a; } } var r = g(); var x = 1; for (var i = 0; i < 3; i++) x += i; return r;", "NaN")]
    [InlineData("function g() { try { throw {}; } catch ({ a = x }) { return a; } } try { g(); return 'none'; } catch (e) { return e.name; } let x = 1; x = x + 1;", "ReferenceError")]
    // A store of something other than a number.
    [InlineData("var x = 1; try { throw {}; } catch ({ a = (x += 'b') }) { } return x;", "1b")]
    [InlineData("var x = 1; try { throw ['b']; } catch ([a, b = (x = a)]) { } return x;", "b")]
    [InlineData("var x = 1; try { throw {}; } catch ({ [(x = 's')]: a }) { } return x;", "s")]
    [InlineData("var x = 1, h; try { throw {}; } catch ({ a = () => { x = 's'; } }) { h = a; } h(); return x;", "s")]
    [InlineData("var x = 1, y = 0; function h() { try { throw {}; } catch ({ a = (x = 's') }) { } } for (var i = 0; i < 3; i++) y += x; h(); return x + y;", "s3")]
    // Numbers stay numbers.
    [InlineData("var x = 1; try { throw {}; } catch ({ a = x++ }) { } return x;", "2")]
    [InlineData("var s = 0; for (var i = 0; i < 4; i++) { try { throw [i]; } catch ([a]) { s += a; } } return s;", "6")]
    public void A_Variable_Used_In_A_Catch_Pattern_Keeps_Its_Value(string body, string expected) => Assert.Equal(expected, Run(body));

    [Theory]
    [InlineData("constructor(y) { }")]
    [InlineData("constructor() { let y = 2; }")]
    [InlineData("constructor() { try { throw 2; } catch (y) { } }")]
    public void A_Field_Initializers_Catch_Pattern_Sees_The_Classs_Scope(string constructor)
        => Assert.Equal("1", Run("var y = 1; class A { x = (() => { try { throw {}; } catch ({ a = y }) { return a; } })(); " + constructor + " } return new A(2).x;"));

    private static string Run(string body)
    {
        using var context = new JSContext();
        return context.Eval("String((function () { " + body + " })())").ToString();
    }
}
