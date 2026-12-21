using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The scope a field initializer resolves names in: the class's, never the constructor's (ECMA-262 15.7.10, an initializer is
/// a method of its own). A name the constructor binds too, as a parameter, a local, a function, a catch parameter, a block's
/// binding around its <c>super()</c> or an arrow's parameter, is the class's binding in the initializer, whichever
/// <c>super()</c> installs it. The expected values are Node's.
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

    // A constructor's parameter list and the statements before its super() call; each binds `a`, but for the last.
    private static readonly (string Parameters, string Statements)[] Constructors =
    [
        ("a", ""),
        ("a = 'default'", ""),
        ("", "let a = 'local';"),
        ("", "var a = 'local';"),
        ("", "function a() {}"),
        ("{ a } = { a: 'pattern' }", ""),
        ("", "try { throw 'c'; } catch (a) {}"),
        ("", ""),
    ];

    // The constructor's body; % stands for its statements. Null for a class without a superclass.
    private static readonly string[] Bodies =
    [
        "% super();",
        "{ let a = 'block'; super(); }",
        "% ((a) => super())('arrow');",
        "% (() => super())();",
        "% eval('super()');",
        "% eval(\"var a = 'eval'; super()\");",
        null,
    ];

    public static TheoryData<string, string, string> Initializers() => new()
    {
        // Class elements reading `a`, how the program reads the field, and the value.
        { "x = a;", "n.x", "outer" },
        { "x = () => a;", "n.x()", "outer" },
        { "#x = a; get xx() { return this.#x; }", "n.xx", "outer" },
        { "x = eval('a');", "n.x", "outer" },
        { "x = typeof a;", "n.x", "string" },
        { "x = (function () { return a; })();", "n.x", "outer" },
        { "x = { a };", "JSON.stringify(n.x)", "{\"a\":\"outer\"}" },
    };

    [Theory]
    [MemberData(nameof(Initializers))]
    public void An_Initializer_Resolves_Names_In_The_Class_Scope(string elements, string read, string expected)
    {
        foreach (var (parameters, statements) in Constructors)
        {
            foreach (var body in Bodies)
            {
                var constructorBody = body == null ? statements : body.Replace("%", statements, StringComparison.Ordinal);
                var heritage = body == null ? "" : "extends B ";
                Check(expected, "(function () { var a = 'outer'; class B {} "
                    + $"class N {heritage}{{ {elements} constructor({parameters}) {{ {constructorBody} }} }} "
                    + $"var n = new N('param'); return String({read}); }})()");
            }
        }
    }

    [Theory]
    // A constructor that binds no name an initializer reads keeps them inline; the result is the same.
    [InlineData("1,b", "class B {} class N extends B { x = 1; y = 'b'; constructor(a) { super(); } } var n = new N(); [n.x, n.y].join()")]
    // The constructor's own parameter is still its own, and a parameter default sees the base class's fields already.
    [InlineData("outer,param,outer", "var a = 'outer'; class A { x = a; y = this.x; constructor(a, b = this.y) { this.p = a; this.q = b; } } var n = new A('param'); [n.x, n.p, n.q].join()")]
    // The function a class's initializers run in is made once per class evaluation, with the class's own scope each time.
    [InlineData("o1,o2", "function make(a) { return class { x = a; constructor(a) {} }; } [new (make('o1'))('p').x, new (make('o2'))('p').x].join()")]
    public void Programs_Give_Nodes_Results(string expected, string source) => Check(expected, source);
}
