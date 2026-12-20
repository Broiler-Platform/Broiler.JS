using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The <c>with</c> objects around a generator or async body that suspends (ECMA-262 9.1.1.2, 14.11 and 27.5.3): the body has its
/// own at every step, and its caller never has them. In a context with the default options and in a script host's.
/// </summary>
public class WithResumptionTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            context.Eval("var result; function out(value) { result = value; }");
            var value = context.Eval(source);
            var result = context.Eval("result");
            Assert.Equal(expected, (result.IsUndefined ? value : result).ToString());
        }
    }

    [Theory]
    [InlineData("(function () { var o = { x: 20 }; var g = (function* () { with (o) { yield; yield x; } })(); g.next(); return g.next().value; })()", "20")]
    [InlineData("(function () { var o = { x: 20 }; var g = (function* () { with (o) { yield; x = 5; yield [x, typeof x].join(); } })(); g.next(); return g.next().value + o.x; })()", "5,number5")]
    // Nested statements, left one by one.
    [InlineData("(function () { var o = { x: 20 }; var g = (function* () { with (o) { with ({ y: 1 }) { yield; yield x + y; } yield typeof y + x; } yield typeof x; })(); g.next(); return [g.next().value, g.next().value, g.next().value].join(); })()", "21,undefined20,undefined")]
    [InlineData("(function () { var g = (function* () { with ({ x: 1 }) with ({ x: 2, [Symbol.unscopables]: { x: true } }) { yield; yield x; } })(); g.next(); return g.next().value; })()", "1")]
    [InlineData("(function () { var x = 3; var g = (function* () { with ({ x: 2, [Symbol.unscopables]: { x: true } }) { yield; yield x; } })(); g.next(); return g.next().value; })()", "3")]
    // The rest of the statement the body was suspended in, where the caller has an eval's variable of the name.
    [InlineData("(function () { eval('var x = 1'); var g = (function* () { with ({ x: 20 }) { var r = [yield, x]; yield r[1]; } })(); g.next(); return g.next().value; })()", "20")]
    [InlineData("(function () { var g = (function* () { with ({ x: 20 }) { eval('var x = 5, z = 3'); yield; yield [x, z].join(); } yield typeof x; })(); g.next(); return [g.next().value, g.next().value].join(); })()", "5,3,undefined")]
    // A closure and an eval made after the resumption.
    [InlineData("(function () { var g = (function* () { with ({ x: 20 }) { yield; yield () => x; } })(); g.next(); return g.next().value(); })()", "20")]
    [InlineData("(function () { var g = (function* () { with ({ x: 20 }) { yield; yield eval('x'); } })(); g.next(); return g.next().value; })()", "20")]
    // throw() and return().
    [InlineData("(function () { var g = (function* () { with ({ x: 1 }) { try { yield; } catch (e) { yield x + e; } } })(); g.next(); return g.throw(4).value; })()", "5")]
    [InlineData("(function () { var r, g = (function* () { with ({ x: 1 }) { try { yield; } finally { r = x; } } })(); g.next(); g.return(4); return r + typeof x; })()", "1undefined")]
    [InlineData("(function () { var g = (function* () { with ({ x: 1 }) { yield; throw x; } })(); g.next(); try { g.next(); } catch (e) { return e + typeof x; } })()", "1undefined")]
    [InlineData("(function () { var o = { x: 20 }; function* f() { with (o) { for (var i = 0; i < 3; i++) yield x++; } } return [...f()].join() + o.x + typeof x; })()", "20,21,2223undefined")]
    [InlineData("(function () { function* i() { with ({ z: 3 }) { var r = yield z; yield r + z; } } function* f() { with ({ y: 2 }) { yield* i(); yield y + typeof z; } } var g = f(); return [g.next().value, g.next(8).value, g.next().value].join(); })()", "3,11,2undefined")]
    public void A_Generator_Resumed_In_A_With_Still_Has_Its_Object(string source, string expected)
        => Check(expected, source);

    [Theory]
    [InlineData("(function () { var g = (function* () { with ({ x: 20 }) { yield; } })(); g.next(); return typeof x; })()", "undefined")]
    [InlineData("(function () { var x = 1; var g = (function* () { with ({ x: 2 }) { yield x; yield x; } })(); g.next(); return [x, eval('x'), g.next().value, x].join(); })()", "1,1,2,1")]
    [InlineData("var o = { x: 20 }; var g = (function* () { with (o) { yield; } })(); g.next(); x = 7; [o.x, x].join()", "20,7")]
    // Nor the generator's own variables.
    [InlineData("(function () { var g = (function* () { var secret = 5; with ({}) { yield; yield secret; } })(); g.next(); return [typeof secret, eval('typeof secret'), typeof globalThis.secret, g.next().value].join(); })()", "undefined,undefined,undefined,5")]
    // Nor a loop's body, nor what follows one that left the generator suspended.
    [InlineData("(function () { var r = []; for (var v of (function* () { with ({ x: 20 }) { yield 1; yield x; } })()) r.push(v, typeof x); return r.join(); })()", "1,undefined,20,undefined")]
    [InlineData("(function () { var [a] = (function* () { with ({ x: 20 }) { yield x; yield x; } })(); return a + typeof x; })()", "20undefined")]
    // Two generators of one function, and a caller inside a with of its own.
    [InlineData("(function () { function* f(v) { with ({ x: v }) { yield; yield x; yield x; } } var a = f(1), b = f(2); a.next(); b.next(); return [a.next().value, b.next().value, b.next().value, a.next().value, typeof x].join(); })()", "1,2,2,1,undefined")]
    [InlineData("(function () { function* f(v) { with ({ x: v }) { yield; yield x; yield x; } } var a = f(1); a.next(); with ({ x: 9 }) { return [x, a.next().value, x, a.next().value, x, a.next().done, x].join(); } })()", "9,1,9,1,9,true,9")]
    [InlineData("(function () { function* f(v) { with ({ x: v }) { yield; yield x; } } var r, a = f(1); with ({ x: 9 }) { a.next(); r = x; } return [r, typeof x, a.next().value, typeof x].join(); })()", "9,undefined,1,undefined")]
    public void The_Caller_Does_Not_See_The_With_Objects_Of_A_Suspended_Generator(string source, string expected)
        => Check(expected, source);

    [Theory]
    [InlineData("(function () { var g; with ({ x: 20 }) { g = function* () { yield x; yield x; }; } var i = g(); return [i.next().value, i.next().value, typeof x].join(); })()", "20,20,undefined")]
    [InlineData("(function () { var g; with ({ x: 20 }) with ({ y: 1 }) { g = (function* (a = x) { yield; with ({ z: 2 }) { yield; yield a + x + y + z; } yield typeof z; })(); } g.next(); g.next(); return [g.next().value, g.next().value].join(); })()", "43,undefined")]
    [InlineData("(function () { var g; with ({ x: 20, [Symbol.unscopables]: { x: true } }) { g = (function* () { with ({ x: 3 }) { yield; yield x; } yield typeof x; })(); } g.next(); return [g.next().value, g.next().value].join(); })()", "3,undefined")]
    [InlineData("(function () { var o = { x: 20 }; with (o) { var g = (function* () { eval('var x = 5'); yield; yield x; })(); } g.next(); return [g.next().value, o.x].join(); })()", "5,20")]
    [InlineData("(function () { var m; with ({ x: 20 }) { m = { *g() { yield; yield x; } }; } var i = m.g(); i.next(); return i.next().value; })()", "20")]
    public void A_Generator_Created_In_A_With_Closes_Over_Its_Object(string source, string expected)
        => Check(expected, source);

    [Theory]
    [InlineData("(function () { (async function () { with ({ x: 20 }) { await 0; out(x); } })(); })()", "20")]
    [InlineData("(function () { var r; (async () => { with ({ x: 20 }) { await 0; out(r + x); } })(); r = typeof x; })()", "undefined20")]
    [InlineData("(function () { with ({ x: 20 }) { (async () => { await 0; out([x, y].join()); })(); } var y = 3; })()", "20,3")]
    [InlineData("(function () { var f; with ({ x: 20 }) { f = async function () { var r = x; await 0; return r + x; }; } f().then(out); })()", "40")]
    [InlineData("(function () { var f; with ({ x: 20 }) { f = { async m() { await 0; return x; } }; } f.m().then(out); })()", "20")]
    [InlineData("(function () { async function f(v) { with ({ x: v }) { await 0; x++; await 0; x++; return x; } } Promise.all([f(20), f(1)]).then(v => out(v.join() + typeof x)); })()", "22,3undefined")]
    [InlineData("(function () { async function* f() { with ({ x: 4 }) { yield; await 0; yield x; } } var i = f(); i.next(); i.next().then(v => out(v.value + typeof x)); })()", "4undefined")]
    [InlineData("(function () { var f; with ({ x: 4 }) { f = async function* () { yield; yield x; }; } var i = f(); i.next(); i.next().then(v => out(v.value + typeof x)); })()", "4undefined")]
    public void An_Async_Function_Keeps_The_With_Objects_Across_An_Await(string source, string expected)
        => Check(expected, source);
}
