using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// What the field initializers of a class run, with and without a written constructor: an initializer is a method of its own,
/// called without a <c>new.target</c> (ECMA-262 7.3.34), so the one of the <c>new</c> that creates the object is nothing its
/// code or the functions it calls can find.
/// </summary>
public class ClassFieldInitializerNewTargetTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            Assert.Equal(expected, context.Eval(source).ToString());
        }
    }

    // The places an initializer stands in; the program's value is the initializer's.
    private static readonly string[] Initializers =
    [
        "new (class { x = %; })().x",
        "new (class { y = 1; x = %; })().x",
        "new (class { ['x'] = %; })().x",
        "new (class { #x = %; get() { return this.#x; } })().get()",
        "new (class { #m() {} x = %; })().x",
        "new (class extends (class {}) { x = %; })().x",
        "new (class extends (class { w = 1; }) { x = %; })().x",
        "new (class extends Array { x = %; })().x",
        "new (class extends Map { #x = %; get() { return this.#x; } })().get()",
        // Inherited by a class that has no field of its own, and by one that has.
        "new (class extends (class { x = %; }) {})().x",
        "new (class extends (class { x = %; }) { y = 1; })().x",
        "new (class { y = new (class { x = %; })().x; })().y",
        "new (class extends (class {}) { #y = new (class { #x = %; get() { return this.#x; } })().get(); get() { return this.#y; } })().get()",
        "Reflect.construct(class { x = %; }, [], function () {}).x",
        "(function () { return new (class { x = %; })().x; })()",
        "(function F() { return new.target ? { r: new (class { x = %; })().x } : new F().r; })()",
    ];

    public static TheoryData<string, string, string> Programs()
    {
        var data = new TheoryData<string, string, string>();
        foreach (var (declaration, value, expected) in new[]
        {
            ("class L { get t() { return 1; } }", "new L().t", "1"),
            ("class L { constructor() { this.n = new.target === L; } }", "new L().n", "true"),
            ("class L { f = 2; get t() { return this.f; } }", "new L().t", "2"),
            ("class K {} class L extends K { get t() { return 3; } }", "new L().t", "3"),
            ("class L extends Array { get t() { return this.length; } }", "new L(1, 2).t", "2"),
            ("function L() { this.n = new.target === L; } L.prototype.t = 4;", "[new L().n, new L().t].join()", "true,4"),
            ("class L { get t() { return 5; } }", "(() => new L().t)()", "5"),
            ("class L { get t() { return 6; } }", "eval('new L().t')", "6"),
            ("", "Object.getPrototypeOf(new Map()) === Map.prototype", "true"),
            ("", "typeof new.target", "undefined"),
            ("", "(() => typeof new.target)()", "undefined"),
            ("", "eval('typeof new.target')", "undefined"),
            ("function f() { return typeof new.target; }", "f()", "undefined"),
            ("var o = { get t() { return typeof new.target; } };", "o.t", "undefined"),
            ("", "typeof Number('1')", "number"),
            ("", "typeof Date()", "string"),
        })
        {
            data.Add(declaration, value, expected);
        }

        return data;
    }

    [Theory]
    [MemberData(nameof(Programs))]
    public void An_Initializer_Runs_Without_The_New_Target_Of_Its_Class(string declaration, string value, string expected)
    {
        foreach (var initializer in Initializers)
            Check(expected, declaration + initializer.Replace("%", value, StringComparison.Ordinal));
    }

    [Theory]
    [InlineData("class A { x = new A(); }")]
    [InlineData("class A { #x = new A(); }")]
    [InlineData("class A extends (class {}) { x = new A(); }")]
    public void Initializers_That_Construct_Without_End_Are_A_Range_Error(string declaration)
        => Check("RangeError", declaration + " try { new A(); } catch (e) { e.name; }");

    [Theory]
    // The frame of initializers that throw is left: what runs next finds the function's own new.target and none pending.
    [InlineData("function F() { try { new E(); } catch (e) {} this.r = new.target === F; } new F().r", "true")]
    [InlineData("function g() { return typeof new.target; } function F() { try { new E(); } catch (e) {} this.r = g(); } new F().r", "undefined")]
    [InlineData("class L { constructor() { this.r = new.target === L; } } try { new E(); } catch (e) {} new L().r", "true")]
    public void A_Throwing_Initializer_Leaves_No_New_Target(string source, string expected)
    {
        Check(expected, "class E { x = (() => { throw 1; })(); } " + source);
        Check(expected, "class E extends (class {}) { #x = (() => { throw 1; })(); } " + source);
    }

    [Theory]
    [InlineData("class D extends B { x = 1; }")]
    [InlineData("class D extends B { #x = 1; }")]
    [InlineData("class D extends B { #m() {} }")]
    [InlineData("class D extends (class extends B { y = 1; }) { x = 1; }")]
    [InlineData("class D extends (class extends B {}) { x = 1; }")]
    [InlineData("class D extends (class extends B { constructor() { super(); } }) { x = 1; }")]
    [InlineData("class D extends (class extends B { y = 1; }) {}")]
    [InlineData("class D extends (class extends B { y = 1; }) { constructor() { super(); } }")]
    public void The_Implicit_Super_Call_Passes_On_The_New_Target_Of_Its_Own_Class(string declaration)
    {
        const string value = "(() => { var d = new D(); return [d instanceof D, d.p === D].join(); })()";
        foreach (var program in new[]
        {
            "%",
            "new (function () { this.r = %; })().r",
            "new (class { constructor() { this.r = %; } })().r",
            "new (class extends Object { constructor() { super(); this.r = %; } })().r",
            "new (class { constructor() {} r = %; })().r",
            "new (class { r = %; })().r",
            "new (class extends B { r = %; })().r",
        })
        {
            Check("true,true", "class B { constructor() { this.p = new.target; } } " + declaration + program.Replace("%", value, StringComparison.Ordinal));
        }

        Check("true,false", "class B { constructor() { this.p = new.target; } } " + declaration
            + " function T() {} new (function () { var d = Reflect.construct(D, [], T); this.r = [d.p === T, d instanceof D].join(); })().r");
    }

    [Theory]
    // Fields that run no code have no frame of their own; the object, and what runs after it, must not show it.
    [InlineData("class A { x = 1; }")]
    [InlineData("class A { x; y = 'a'; z = 1n; t = true; f = false; n = null; }")]
    [InlineData("class A { #x = 1; #m() {} }")]
    [InlineData("class A { [(k++, 'x')] = 1; }")]
    [InlineData("class A { x = 1; } A = class extends A {};")]
    public void Literal_Fields_Leave_The_New_Target_Of_What_Runs_Next(string declaration)
        => Check("true,true,undefined,true", "var k = 0; " + declaration + " function g() { return typeof new.target; } "
            + "function F() { var a = new A(); this.r = [a instanceof A, new.target === F, g(), new (class { x = new A(); })().x instanceof A].join(); } new F().r");

    [Fact]
    public void A_Trap_That_A_Field_Runs_Has_No_New_Target()
        => Check("undefined", "class P { constructor() { return new Proxy({}, { defineProperty(t, k, d) { t.n = typeof new.target; return true; } }); } } "
            + "class D extends P { x = 1; } new D().n");

    // Ways to ask for new.target in an initializer; each gives the type of what it finds.
    private static readonly string[] NewTargets =
    [
        "typeof new.target",
        "(() => typeof new.target)()",
        "(() => () => typeof new.target)()()",
        "eval('typeof new.target')",
        "eval('new.target') === undefined ? 'undefined' : 'other'",
        "eval('() => typeof new.target')()",
        "(() => eval('typeof new.target'))()",
        "eval('eval(\"typeof new.target\")')",
        "eval('(() => eval(\"typeof new.target\"))()')",
        "((a = new.target) => typeof a)()",
        "Object.keys(new (class { [typeof new.target] = 1; })())[0]",
        "Object.keys(new (class { constructor() {} [eval('typeof new.target')] = 1; })())[0]",
        "typeof new (class { constructor() {} y = new.target; })().y",
        "typeof new (class extends Object { constructor() { super(); } y = eval('new.target'); })().y",
        "typeof (class { static y = new.target; }).y",
    ];

    // Fields that hold the initializer, and how the object's value is read.
    private static readonly (string Field, string Read)[] Fields =
    [
        ("x = %;", "o.x"),
        ("y = 1; x = %; z = 2;", "o.x"),
        ("x = () => %;", "o.x()"),
        ("#x = %; get() { return this.#x; }", "o.get()"),
        ("['x'] = %;", "o.x"),
        ("accessor x = %;", "o.x"),
        ("accessor #x = %; get() { return this.#x; }", "o.get()"),
    ];

    [Theory]
    // Each constructor sets p to whether its own new.target is the class, after the initializers have run or before.
    [InlineData("class N { constructor() { this.p = new.target === N; } % }")]
    [InlineData("class N { constructor(p = new.target === N) { this.p = p; } % }")]
    [InlineData("class N { constructor() { this.p = (() => new.target === N)(); } % }")]
    [InlineData("class N { constructor() { this.p = eval('new.target === N'); } % }")]
    [InlineData("class N { constructor() { this.p = (() => eval('new.target === N'))(); } % }")]
    [InlineData("class N extends Array { constructor() { super(); this.p = new.target === N; } % }")]
    [InlineData("class N extends Object { constructor() { var p = new.target === N; super(); this.p = p; } % }")]
    // The super call passes the real new.target on.
    [InlineData("class N extends B { constructor() { super(); } % }")]
    [InlineData("class N extends B { constructor() { super(); this.q = new.target; } % }")]
    [InlineData("class N extends B { constructor() { eval('super()'); } % }")]
    public void An_Initializer_Beside_A_Written_Constructor_Has_No_New_Target(string declaration)
    {
        foreach (var (field, read) in Fields)
        {
            foreach (var newTarget in NewTargets)
            {
                Check("undefined,true,true", "class B { constructor() { this.p = new.target === N; } } "
                    + declaration.Replace("%", field.Replace("%", newTarget, StringComparison.Ordinal), StringComparison.Ordinal)
                    + " var o = new N(); [" + read + ", o.p, o instanceof N].join()");
            }
        }
    }

    [Theory]
    // A super call in an arrow or in eval code constructs with the real new.target.
    [InlineData("(() => super())();")]
    [InlineData("(() => (() => super())())();")]
    [InlineData("eval('super()');")]
    [InlineData("(() => eval('super()'))();")]
    [InlineData("eval('(() => super())()');")]
    public void A_Nested_Super_Call_Keeps_The_New_Target(string superCall)
        => Check("true,true", "class B { constructor() { this.p = new.target === N; } } class N extends B { constructor() { " + superCall
            + " } x = new.target; } var o = new N(); [o.p, o instanceof N].join()");

    [Theory]
    // The same for a static field, whose initializer is compiled in the scope around the class.
    [InlineData("(function F() { return %; })()")]
    [InlineData("new (function F() { this.r = %; })().r")]
    [InlineData("new (class { constructor() { this.r = %; } })().r")]
    [InlineData("new (class { constructor() { this.r = (() => %)(); } })().r")]
    [InlineData("new (class { constructor() { this.r = eval(`%`); } })().r")]
    public void A_Static_Initializer_Has_No_New_Target_Of_The_Function_Around_It(string source)
    {
        foreach (var newTarget in NewTargets)
        {
            foreach (var value in new[]
            {
                "(class { static x = %; }).x",
                "(class { static #x = %; static get() { return this.#x; } }).get()",
                "(class { static accessor x = %; constructor() {} }).x",
            })
            {
                Check("undefined", source.Replace("%", value.Replace("%", newTarget, StringComparison.Ordinal), StringComparison.Ordinal));
            }
        }
    }

    [Theory]
    // A function in an initializer has a new.target of its own.
    [InlineData("new (function G() { this.r = new.target === G; })().r", "true")]
    [InlineData("eval('new (function G() { this.r = new.target === G; })().r')", "true")]
    [InlineData("(function () { return typeof new.target; })()", "undefined")]
    [InlineData("new (class Z { constructor() { this.r = new.target === Z; } y = 1; })().r", "true")]
    [InlineData("new (class Z extends Object { constructor() { super(); this.r = eval('new.target === Z'); } y = 1; })().r", "true")]
    [InlineData("(() => { var r; class Z { static { r = typeof new.target; } } return r; })()", "undefined")]
    public void A_Function_In_An_Initializer_Has_Its_Own_New_Target(string value, string expected)
    {
        Check(expected, "new (class { constructor() {} x = " + value + "; })().x");
        Check(expected, "new (class extends Array { constructor() { super(); } #x = " + value + "; get() { return this.#x; } })().get()");
        Check(expected, "new (class { x = " + value + "; })().x");
    }
}
