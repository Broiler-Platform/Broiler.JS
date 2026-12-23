using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Compiler.Tests;

/// <summary>
/// A numeric local on the left of an operator keeps the value it had when it was read, whatever a later operand writes to it
/// (milestone SJL-15.5, commit 9a; ECMA-262 13.15.4, EvaluateStringOrNumericBinaryExpression). The guarded numeric tree read
/// it only once every operand had run. Each row runs with the tree in both of its forms, and without it.
/// </summary>
[Collection(Phase3DiagnosticsCollection.Name)]
public sealed class NumericOperandOrderTests
{
    private static string Eval(string body, bool ordered, bool speculation)
    {
        var previousOrder = NumericTreeOrdering.Enabled;
        var previousSpeculation = NumericSpeculation.Enabled;
        NumericTreeOrdering.Enabled = ordered;
        NumericSpeculation.Enabled = speculation;
        try
        {
            using var context = new JSContext();
            return context.Eval("(function () { " + body + " })()").ToString();
        }
        finally
        {
            NumericTreeOrdering.Enabled = previousOrder;
            NumericSpeculation.Enabled = previousSpeculation;
        }
    }

    [Theory]
    // A later operand assigns the local.
    [InlineData("var x = 1; return x + (x = 5);", "6")]
    [InlineData("var x = 1; return x - (x = 5);", "-4")]
    [InlineData("var x = 1; return x * (x += 5);", "6")]
    [InlineData("var x = 1; return x ** (x = 2);", "1")]
    [InlineData("var x = 1; return x | (x = 6);", "7")]
    [InlineData("var x = 1; return x + x++;", "2")]
    [InlineData("var x = 1; return x + ++x;", "3")]
    [InlineData("var x = 1; return x + (x = 5) + x;", "11")]
    [InlineData("var x = 1; return (x + 1) * (x + 2) - (x = 5);", "1")]
    [InlineData("var x = 2; return x * (x = 3) + x * (x = 4);", "18")]
    [InlineData("var x = 1; return x + (x ? x = 5 : 0);", "6")]
    [InlineData("let x = 1; return x + (x = 5);", "6")]
    [InlineData("for (var i = 0, r = []; i < 3;) r.push(i + (i += 1)); return r;", "1,3,5")]
    // A later operand calls code that writes it.
    [InlineData("var x = 1, g = () => { x = 5; return 1 }; return x + g();", "2")]
    [InlineData("var x = 1, g = () => { x = 5; return 1 }; return x - g() - x;", "-5")]
    [InlineData("var x = 1, o = { get p() { x = 5; return 1 } }; return x + o.p;", "2")]
    [InlineData("var i = 0, s = 0, step = () => { i += 2; return 1 }; while (i < 6) s += i * step(); return s;", "6")]
    [InlineData("var pos = 0, next = () => pos++; return pos * 100 + next() * 10 + next();", "1")]
    // A coercion between two operands writes it, though the later operand is a plain name.
    [InlineData("var x = 1, o = { valueOf() { x = 5; return 1 } }; return x + o * 2;", "3")]
    [InlineData("var x = 1, o = { valueOf() { x = 5; return 1 } }; return x + o + x;", "7")]
    [InlineData("var x = 1, o = { valueOf() { x = 5; return 1 } }; return x + (o + x);", "3")]
    // What is stored back into the local itself.
    [InlineData("var x = 1; x = x + (x = 5) + x; return x;", "11")]
    [InlineData("var x = 1; x *= x + (x = 5); return x;", "6")]
    // A global getter that a plain name reads.
    [InlineData("var x = 1; Object.defineProperty(globalThis, 'gg', { configurable: true, get() { x = 5; return 1 } }); return x + gg;", "2")]
    [InlineData("var x = 1; Object.defineProperty(globalThis, 'gg', { configurable: true, get() { x = 5; return 1 } }); return x * 2 + gg;", "3")]
    public void A_numeric_local_is_read_at_its_own_place(string body, string expected)
    {
        Assert.Equal(expected, Eval(body, ordered: true, speculation: true));
        Assert.Equal(expected, Eval(body, ordered: false, speculation: true));
        Assert.Equal(expected, Eval(body, ordered: true, speculation: false));
    }

    /// <summary>A name read through a <c>var</c> over a global accessor runs its getter too.</summary>
    [Fact]
    public void A_global_accessor_under_a_var_is_code()
    {
        using var context = new JSContext();
        context.Eval("var write; Object.defineProperty(globalThis, 'gv', { configurable: true, get() { if (write) write(); return 1 }, set() {} });");
        Assert.Equal("2", context.Eval("var gv; (function () { var x = 1; write = () => { x = 5 }; return x + gv; })()").ToString());
        Assert.Equal("3", context.Eval("var gv; (function () { var x = 1; write = () => { x = 5 }; return x + gv * 2; })()").ToString());
    }
}
