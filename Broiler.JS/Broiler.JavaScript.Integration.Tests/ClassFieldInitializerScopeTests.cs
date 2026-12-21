using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The scope a field initializer's names resolve in: the class's, as the method of its own the initializer is
/// (ECMA-262 15.7.10), and never that of the constructor which installs the field, of an arrow around the <c>super()</c> that
/// does, or of a block between them.
/// </summary>
public class ClassFieldInitializerScopeTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            Assert.Equal(expected, context.Eval(source).ToString());
        }
    }

    // Initializers that read `a`; each is the field x, or y beside others, and gives what it finds.
    private static readonly string[] Initializers =
    [
        "x = a;",
        "x = (() => a)();",
        "x = (function () { return a; })();",
        "x = eval('a');",
        "x = (() => eval('a'))();",
        "x = new (class { y = a; })().y;",
        "#x = a; get x() { return this.#x; }",
        "['x'] = `${a}`;",
        "accessor x = a;",
        "y = 1; x = ({ a }).a; #m() {}",
    ];

    [Theory]
    [InlineData("class N { % constructor(a) { this.c = a; } }")]
    [InlineData("class N { % constructor(a = 'p') { this.c = a; } }")]
    [InlineData("class N { % constructor(...a) { this.c = a[0]; } }")]
    [InlineData("class N { % constructor([a]) { this.c = a; } }")]
    [InlineData("class N { % constructor({ length: a }) { this.c = a; } }")]
    [InlineData("class N { % constructor() { var a = 'v'; this.c = a; } }")]
    [InlineData("class N { % constructor() { let a = 'v'; this.c = a; } }")]
    [InlineData("class N { % constructor() { function a() {} this.c = typeof a; } }")]
    [InlineData("class N { % constructor() { class a {} this.c = typeof a; } }")]
    [InlineData("class N { % constructor() { try { throw 'v'; } catch (a) { this.c = a; } } }")]
    [InlineData("class N { % constructor(a) { this.c = eval('a'); } }")]
    [InlineData("class N extends B { % constructor(a) { super(); this.c = a; } }")]
    [InlineData("class N extends B { % constructor() { let a = 'v'; super(); this.c = a; } }")]
    [InlineData("class N extends B { % constructor() { { let a = 'v'; super(); this.c = a; } } }")]
    [InlineData("class N extends B { % constructor() { (a => super())('v'); this.c = 1; } }")]
    [InlineData("class N extends B { % constructor() { for (let a of ['v']) super(); this.c = 1; } }")]
    [InlineData("class N extends B { % constructor() { try { throw 'v'; } catch (a) { super(); } this.c = 1; } }")]
    [InlineData("class N extends B { % constructor(a) { if (a) super(); else super(); this.c = a; } }")]
    [InlineData("class N extends B { % constructor(a) { eval('super()'); this.c = a; } }")]
    [InlineData("class N extends B { % constructor(a) { (() => eval('super()'))(); this.c = a; } }")]
    public void An_Initializer_Sees_The_Class_Scope_And_Not_The_Constructor(string declaration)
    {
        foreach (var initializer in Initializers)
        {
            Check("outer,true", "var a = 'outer'; class B {} "
                + declaration.Replace("%", initializer, StringComparison.Ordinal)
                + " var o = new N('arg'); [o.x, o.c !== undefined].join()");
        }
    }

    [Theory]
    // A name only the constructor binds is none of the initializer's.
    [InlineData("class N { x = typeof b; constructor(b) {} }", "new N(1).x", "undefined")]
    [InlineData("class N extends B { x = typeof b; constructor() { let b = 1; super(); } }", "new N().x", "undefined")]
    [InlineData("class N { x = (() => { try { return b; } catch (e) { return e.name; } })(); constructor(b) {} }", "new N(1).x", "ReferenceError")]
    // An assignment in an initializer writes the class's scope; the constructor's binding keeps its value.
    [InlineData("class N { x = (a = 'w'); constructor(a) { this.c = a; } }", "[new N('arg').c, a].join()", "arg,w")]
    [InlineData("class N extends B { x = (a = 'w'); constructor(a) { super(); this.c = a; } }", "[new N('arg').c, a].join()", "arg,w")]
    // The rest of what an initializer sees is unchanged by the function it runs in.
    [InlineData("class N { #p = 2; x = [a, this.#p, typeof new.target].join(); constructor(a) {} }", "new N(1).x", "outer,2,undefined")]
    [InlineData("class P { m() { return 'pm'; } } class N extends P { x = [a, super.m(), this instanceof N].join(); constructor(a) { super(); } }", "new N(1).x", "outer,pm,true")]
    [InlineData("class N { x = [a, N.name].join(); constructor(a) { this.y = this.x; } }", "new N(1).y", "outer,N")]
    [InlineData("class N { x = a; constructor(a, o = this.x) { this.y = o; } }", "new N(1).y", "outer")]
    [InlineData("class N { x = a; constructor(a) {} }", "[new N(1).x, new N(2).x, Object.keys(new N(3)).join()].join()", "outer,outer,x")]
    public void An_Initializer_In_The_Class_Scope_Keeps_Its_Object(string declaration, string value, string expected)
        => Check(expected, "var a = 'outer'; class B {} " + declaration + " " + value);
}
