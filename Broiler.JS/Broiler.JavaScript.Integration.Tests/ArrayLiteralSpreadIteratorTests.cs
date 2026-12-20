using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A spread of an array in an array literal uses the array's iterator (ECMA-262 13.2.4.1), as a spread argument does. The
/// elements were copied whatever the iterator was.
/// </summary>
public class ArrayLiteralSpreadIteratorTests
{
    // Each row runs in a realm of its own, so it may leave the built-in prototypes changed.
    private const string Prelude = """
        var AP = Array.prototype, values = AP[Symbol.iterator], AIP = Object.getPrototypeOf([][Symbol.iterator]()), next = AIP.next;
        var count = 0;
        function own(method) { var a = [5, 6]; a[Symbol.iterator] = method; return a; }
        function getter(get) { var a = [1, 2, 3]; Object.defineProperty(a, 0, { get() { get(a); return 0; } }); return a; }
        function args() { return AP.slice.call(arguments); }
        """;

    [Theory]
    [InlineData("", "[5, 6]", "[5,6]")]
    [InlineData("", "[1, , 2]", "[1,null,2]")]
    [InlineData("AP[1] = 'p';", "[1, , 2]", "[1,\"p\",2]")]
    [InlineData("", "new (class extends Array { })(5, 6)", "[5,6]")]
    // The array's own iterator, or one it inherits.
    [InlineData("", "own(function* () { yield this.length; })", "[2]")]
    [InlineData("", "own(AP.keys)", "[0,1]")]
    [InlineData("", "own(undefined)", "TypeError")]
    [InlineData("", "own(null)", "TypeError")]
    [InlineData("", "own(1)", "TypeError")]
    [InlineData("", "own(() => 1)", "TypeError")]
    [InlineData("", "new (class extends Array { *[Symbol.iterator]() { yield 8; } })(5, 6)", "[8]")]
    [InlineData("", "Object.setPrototypeOf([5, 6], { *[Symbol.iterator]() { yield 7; } })", "[7]")]
    [InlineData("", "Object.setPrototypeOf([5, 6], null)", "TypeError")]
    [InlineData("AP[Symbol.iterator] = function* () { yield this.length; };", "[5, 6]", "[2]")]
    [InlineData("delete AP[Symbol.iterator];", "[5, 6]", "TypeError")]
    // The step of the array iterator.
    [InlineData("AIP.next = function () { var r = next.call(this); if (!r.done) r.value *= 2; return r; };", "[5, 6]", "[10,12]")]
    [InlineData("Object.defineProperty(AIP, 'next', { get() { count++; return next; } });", "count ? [count] : [5, 6]", "[5,6]")]
    [InlineData("delete AIP.next;", "[5, 6]", "TypeError")]
    [InlineData("AIP.next = null; AIP.next = next;", "[5, 6]", "[5,6]")]
    // A getter among the elements changes the array, its iterator or the step. The iterator and its step are read once.
    [InlineData("", "getter(a => { if (a.length < 5) a.push(7); })", "[0,2,3,7]")]
    [InlineData("", "getter(a => { a.length = 2; })", "[0,2]")]
    [InlineData("", "getter(a => { a[Symbol.iterator] = null; })", "[0,2,3]")]
    [InlineData("", "getter(a => { AIP.next = null; })", "[0,2,3]")]
    public void A_Spread_Uses_The_Arrays_Iterator(string setup, string array, string expected)
    {
        foreach (var literal in new[] { $"[...{array}]", $"args(...{array})", $"drive(function* () {{ return [...{array}, yield 9]; }}).slice(0, -1)" })
        {
            using var context = new JSContext();
            var actual = context.Eval(Prelude
                + "\nfunction drive(body) { var g = body(); g.next(); return g.next(9).value; }\n"
                + setup
                + $"\nvar result; try {{ result = {literal}; }} catch (e) {{ result = e; }}"
                // JSON.stringify reads an array without its iterator.
                + "\nresult instanceof Error ? result.name : JSON.stringify(result)").ToString();
            Assert.Equal((literal, expected), (literal, actual));
        }
    }

    [Fact]
    public void The_Iterator_And_Its_Step_Are_Read_Once()
    {
        using var context = new JSContext();
        var log = context.Eval(Prelude + """

            var log = [], a = [5, 6];
            Object.defineProperty(a, Symbol.iterator, { get() { log.push('iterator'); return values; } });
            Object.defineProperty(AIP, 'next', { get() { log.push('next'); return next; } });
            log.push(String(args.apply(null, [1, ...a, 2])));
            log.join(' ')
            """).ToString();
        Assert.Equal("iterator next 1,5,6,2", log);
    }

    [Fact]
    public void An_Array_Of_Another_Realm_Uses_That_Realms_Iterator()
    {
        using var other = new JSContext();
        var foreign = other.Eval("Array.prototype[Symbol.iterator] = function* () { yield 'other'; }; [5, 6]");
        using var context = new JSContext();
        context["foreign"] = foreign;
        Assert.Equal("other", context.Eval("String([...foreign])").ToString());
        Assert.Equal("5,6", context.Eval("String([...[5, 6]])").ToString());
    }
}
