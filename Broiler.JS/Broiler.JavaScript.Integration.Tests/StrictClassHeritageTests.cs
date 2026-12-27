using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

// Every part of a class is strict mode code (ECMA-262 11.2.2), its superclass's expression included. In a sloppy function
// a failing store or delete there was silent, where the same expression in a computed key threw.
public class StrictClassHeritageTests
{
    private const string Prelude = "function run(f) { try { return String(f()); } catch (e) { return e.name; } } var z = Object.freeze({ a: 1 }), o = { a: 0 };";

    private static string Run(string body)
    {
        using var context = new JSContext();
        return context.Eval(Prelude + " run(function () { " + body + " })").ToString();
    }

    [Theory]
    [InlineData("z.a = 2")]
    [InlineData("z.b = 1")]
    [InlineData("z.a++")]
    [InlineData("z.a += 1")]
    [InlineData("delete z.a")]
    [InlineData("(5).x = 1")]
    [InlineData("({ get a() { return 1; } }).a = 2")]
    [InlineData("[z.a] = [3]")]
    public void AFailingStoreInTheSuperclassExpressionThrows(string store)
    {
        Assert.Equal("TypeError", Run("class A extends (" + store + ", Object) { } return 'silent';"));
        Assert.Equal("TypeError", Run("return typeof class extends (" + store + ", Object) { };"));
        Assert.Equal("TypeError", Run("return [1, class extends (class extends (" + store + ", Object) { }) { }].length;"));
    }

    [Theory]
    [InlineData("return [].concat(1, class extends (o.a = 7, Object) { }, 2).length + ':' + o.a;", "3:7")]
    [InlineData("for (var c = class extends (o.a++, Object) { }; ;) break; return typeof c + o.a;", "function1")]
    [InlineData("return 'x' + typeof class extends (delete o.a, Object) { } + ('a' in o);", "xfunctionfalse")]
    [InlineData("return (function* () { yield 1; yield typeof class extends (o.a = 3, Object) { }; })().next().value;", "1")]
    public void AStoreThatSucceedsIsAsBeforeWhereverTheClassStands(string body, string expected) => Assert.Equal(expected, Run(body));

    // The strictness ends with the expression, whether it completes or throws, and a sloppy function it calls stays sloppy.
    [Theory]
    [InlineData("class A extends (o.a = 1, Object) { } z.a = 9; return 'silent';")]
    [InlineData("try { class A extends (z.a = 1, Object) { } } catch (e) { } z.a = 9; return 'silent';")]
    [InlineData("var f = new Function('z', 'z.a = 9; return Object;'); class A extends (o.a = 1, f(z)) { } return 'silent';")]
    public void TheCodeAroundItStaysSloppy(string body) => Assert.Equal("silent", Run(body));

    // A `yield` or an `await` in the expression suspends inside class code: it is strict on both sides of the suspension, and
    // the handler that catches what it throws, the code after it and the consumer between the steps are not.
    private const string Steps = "function steps(g) { var i = g(), x; do { x = i.next(); z.a = 9; } while (!x.done); return x.value; } ";

    [Theory]
    [InlineData("class A extends (yield 1, z.a = 2, Object) { }")]
    [InlineData("class A extends (z.a = 2, yield 1, Object) { }")]
    [InlineData("class A { [(yield 1, delete z.a)]() { } }")]
    [InlineData("class A { static [(yield* [1, 2], z.a++)] = 1; }")]
    [InlineData("class A extends (class { [(yield 1, z.a = 2)]() { } }) { }")]
    public void AFailingStoreBesideASuspensionThrows(string @class)
    {
        Assert.Equal("TypeError", Run(Steps + "return steps(function* () { " + @class + " return 'silent'; });"));
        Assert.Equal("TypeError then sloppy", Run(Steps + "return steps(function* () { try { " + @class + " } catch (e) { z.a = 3; yield 5; z.a = 4; return e.name + ' then sloppy'; } });"));
        Assert.Equal("TypeError", Run(Steps + "return steps(function* () { try { " + @class + " } finally { z.a = 3; } });"));
    }

    [Theory]
    [InlineData("return steps(function* () { class A extends (yield 1, o.a = 2, Object) { } z.a = 3; yield 2; z.a = 4; return o.a; });", "2")]
    [InlineData("var i = (function* () { try { class A { [(yield 1, z.a = 2)]() { } } } catch (e) { z.a = 3; yield e.name; } })(); i.next(); z.a = 5; return i.throw(new RangeError()).value;", "RangeError")]
    [InlineData("var i = (function* () { try { class A { [(yield 1, z.a = 2)]() { } } } finally { z.a = 3; o.a = 8; } })(); i.next(); return i.return(6).value + o.a;", "14")]
    public void TheCodeAroundASuspensionStaysSloppy(string body, string expected) => Assert.Equal(expected, Run(Steps + body));

    [Fact]
    public void AnAwaitSuspendsClassCodeToo()
    {
        using var context = new JSContext();
        context.Execute(Prelude + """
            var r = '';
            (async function () {
                try { class A extends (await 1, z.a = 2, Object) { } r += 'silent'; } catch (e) { z.a = 3; await 1; z.a = 4; r += e.name; }
                try { class B { [(await Promise.reject(new RangeError()), z.a = 2)]() { } } } catch (e) { z.a = 3; r += ' ' + e.name; }
            })();
            """);
        Assert.Equal("TypeError RangeError", context.Eval("r").ToString());
    }
}
