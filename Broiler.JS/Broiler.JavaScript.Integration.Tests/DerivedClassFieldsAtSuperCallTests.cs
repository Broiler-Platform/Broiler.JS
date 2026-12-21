using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// When a derived class's fields and private methods are installed: by the <c>super(...)</c> call that binds <c>this</c>, right
/// after the binding and before anything after the call runs (ECMA-262 13.3.7.1, step 11, InitializeInstanceElements), whether
/// that call stands in the constructor, in an arrow in it, in a direct eval or in an arrow in eval code. The expected values are
/// Node's (24), but for <c>accessor</c>, which it lacks.
/// </summary>
public class DerivedClassFieldsAtSuperCallTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            Assert.Equal(expected, context.Eval(source).ToString());
        }
    }

    // Where the super() call stands in the constructor of N; % is its argument list.
    private static readonly string[] Sites =
    [
        "super(%);",
        "(() => super(%))();",
        "(() => (() => super(%))())();",
        "eval('super(%)');",
        "(() => eval('super(%)'))();",
        "eval('(() => super(%))()');",
        "eval('eval(\"super(%)\")');",
        "var f; eval('f = () => super(%)'); f();",
        "if (c) super(%); else super(%);",
        "if (c) eval('super(%)'); else (() => super(%))();",
    ];

    public static TheoryData<string, string, string> Elements() => new()
    {
        // Class elements of N, what the constructor reads after the call, and the value read.
        { "x = 1;", "this.x", "1" },
        { "x = 1; y2 = this.x + 1;", "this.y2", "2" },
        { "x = q;", "this.x", "outer" },
        { "x = this.constructor.name;", "this.x", "N" },
        { "[k] = 5;", "this.kk", "5" },
        { "x = () => this;", "this.x() === this", "true" },
        { "x = super.m();", "this.x", "m" },
        { "#p = 2; static g(o) { return o.#p; }", "N.g(this)", "2" },
        { "#m() { return 3; } static g(o) { return o.#m(); }", "N.g(this)", "3" },
        { "get #a() { return 4; } static g(o) { return o.#a; }", "N.g(this)", "4" },
        { "accessor z = 6;", "this.z", "6" },
    };

    [Theory]
    [MemberData(nameof(Elements))]
    public void The_Super_Call_That_Binds_This_Installs_The_Fields(string elements, string read, string expected)
    {
        foreach (var site in Sites)
        {
            var call = site.Replace("%", "", StringComparison.Ordinal);
            Check($"{expected},{expected},true,true",
                "(function () { var q = 'outer'; var k = 'kk'; class B { m() { return 'm'; } } "
                + $"class N extends B {{ {elements} constructor(c) {{ {call} this.y = {read}; }} }} "
                + "var t = new N(true), u = new N(false); return [t.y, u.y, t instanceof N, u instanceof N].join(); })()");
        }
    }

    [Theory]
    // The issue's two programs.
    [InlineData("{\"x\":1}", "class B {} class N extends B { x = 1; constructor() { (() => super())(); } } JSON.stringify(new N())")]
    [InlineData("{\"x\":1,\"y\":1}", "class B {} class N extends B { x = 1; constructor() { eval('super()'); this.y = this.x } } JSON.stringify(new N())")]
    // Within the eval code, the code after the super() sees the fields too.
    [InlineData("{\"x\":1,\"y\":1}", "class B {} class N extends B { x = 1; constructor() { eval('super(); this.y = this.x'); } } JSON.stringify(new N())")]
    // The initializers run once, after the superclass constructor and before the code after the call.
    [InlineData("c,init,after,body", "var log = []; class B {} class N extends B { x = log.push('init'); constructor() { log.push('c'); eval('super(); log.push(\"after\")'); log.push('body'); } } new N(); log.join()")]
    [InlineData("A,N", "class A { constructor() { this.order = ['A']; } } class N extends A { x = this.order.length; constructor() { eval('super()'); this.order.push('N'); } } new N().order.join()")]
    // The call's value is the object it binds.
    [InlineData("true,true,true", "class B {} [new (class extends B { x = 1; constructor() { var r = super(); this.s = r === this; } })().s, "
        + "new (class extends B { x = 1; constructor() { var r = (() => super())(); this.s = r === this; } })().s, "
        + "new (class extends B { x = 1; constructor() { var r = eval('super()'); this.s = r === this; } })().s].join()")]
    // A second super() throws at the binding, before it installs anything again.
    [InlineData("1,ReferenceError", "var n = 0; class B {} class N extends B { x = ++n; constructor() { var f = () => super(); f(); try { f(); } catch (e) { this.e = e.constructor.name; } } } var o = new N(); [n, o.e].join()")]
    [InlineData("1,ReferenceError", "var n = 0; class B {} class N extends B { x = ++n; constructor() { eval('super()'); try { eval('super()'); } catch (e) { this.e = e.constructor.name; } } } var o = new N(); [n, o.e].join()")]
    [InlineData("1,ReferenceError", "var n = 0; class B {} class N extends B { x = ++n; constructor() { super(); try { eval('super()'); } catch (e) { this.e = e.constructor.name; } } } var o = new N(); [n, o.e].join()")]
    // A superclass constructor that returns an object the private field is on already.
    [InlineData("true,TypeError", "class B { constructor(o) { return o; } } class N extends B { #x = 1; static h(o) { return #x in o; } constructor(o) { eval('super(o)'); } } "
        + "var o = {}; new N(o); var r = [N.h(o)]; try { new N(o); } catch (e) { r.push(e.constructor.name); } r.join()")]
    // An initializer that throws throws out of the super() call.
    [InlineData("RangeError", "class B {} class N extends B { x = (() => { throw new RangeError(); })(); constructor() { try { eval('super()'); } catch (e) { this.c = e.constructor.name; } } } new N().c")]
    // No super() call: the constructor throws, unless it returns an object.
    [InlineData("ReferenceError", "class B {} class N extends B { x = 1; constructor() { eval('1'); } } try { new N(); } catch (e) { e.constructor.name }")]
    [InlineData("{\"a\":1}", "class B {} class N extends B { x = 1; constructor() { eval('1'); return { a: 1 }; } } JSON.stringify(new N())")]
    // A class in eval code, and an initializer that reads a variable eval code declared around the class.
    [InlineData("{\"x\":5,\"y\":5}", "(function () { var q = 5; return eval(\"class N extends Object { x = q; constructor() { eval('super()'); this.y = this.x; } }; JSON.stringify(new N())\"); })()")]
    [InlineData("{\"x\":9,\"y\":9}", "(function () { var q = 8; return (function () { eval('var q = 9'); return JSON.stringify(new (class N extends Object { x = q; constructor() { eval('super()'); this.y = this.x; } })()); })(); })()")]
    // A class inside a with statement.
    [InlineData("{\"x\":6,\"y\":6}", "(function () { var o = { q: 6 }; with (o) { return JSON.stringify(new (class N extends Object { x = q; constructor() { eval('super()'); this.y = this.x; } })()); } })()")]
    [InlineData("{\"x\":7,\"y\":7}", "(function () { var o = { q: 7 }; with (o) { return JSON.stringify(new (class N extends Object { x = q; constructor() { (() => super())(); this.y = this.x; } })()); } })()")]
    // An initializer still has no new.target.
    [InlineData("undefined", "class B {} class N extends B { x = new.target; constructor() { eval('super()'); this.t = typeof this.x; } } new N().t")]
    [InlineData("undefined", "class B {} class N extends B { x = eval('typeof new.target'); constructor() { (() => super())(); } } new N().x")]
    // A derived class of a builtin.
    [InlineData("2,1,1", "class N extends Array { x = 1; constructor() { eval('super(1, 2)'); this.y = this.x; } } var n = new N(); [n.length, n.x, n.y].join()")]
    public void Programs_Give_Nodes_Results(string expected, string source) => Check(expected, source);
}
