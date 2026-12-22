using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// An anonymous class takes the name its site gives it before its static fields and blocks run (ECMA-262 15.7.14, step
/// SetFunctionName), so `this.name` is that name in them. Only a declaration, `var C = class { }`, named it in time. And a
/// parenthesised target names nothing, in a pattern's default as in an assignment.
/// </summary>
public class ClassNameBeforeStaticElementsTests
{
    [Theory]
    [InlineData("let C; C = class { static n = this.name }; C.n", "C")]
    [InlineData("let C; C ??= class { static n = this.name }; C.n", "C")]
    [InlineData("let C; C = (class { static { this.n = this.name } }); C.n", "C")]
    [InlineData("let [C = class { static n = this.name }] = []; C.n", "C")]
    [InlineData("let { C = class { static n = this.name } } = {}; C.n", "C")]
    [InlineData("let C; ({ x: C = class { static n = this.name } } = {}); C.n", "C")]
    [InlineData("((c = class { static n = this.name }) => c.n)()", "c")]
    [InlineData("(({ c = class { static n = this.name } }) => c.n)({})", "c")]
    [InlineData("({ k: class { static n = this.name } }).k.n", "k")]
    [InlineData("({ 5: class { static n = this.name } })[5].n", "5")]
    [InlineData("(class { static k = class { static n = this.name } }).k.n", "k")]
    [InlineData("new (class { k = class { static n = this.name } })().k.n", "k")]
    [InlineData("new (class { #p = class { static n = this.name }; g() { return this.#p.n } })().g()", "#p")]
    public void A_Name_The_Source_Fixes(string code, string expected) => Assert.Equal(expected, Run(code));

    [Theory]
    [InlineData("var k = 'a'; ({ [k]: class { static n = this.name } }).a.n", "a")]
    [InlineData("({ [5]: class { static n = this.name } })[5].n", "5")]
    [InlineData("var s = Symbol('d'); ({ [s]: class { static n = this.name } })[s].n", "[d]")]
    [InlineData("var c = 0, k = { toString() { c++; return 's' } }; ({ [k]: class { static n = this.name } }); c", "1")]
    [InlineData("var o = { ['a']: class { static o = { ['b']: class { static n = this.name } }; static n = this.name } }; [o.a.n, o.a.o.b.n].join()", "a,b")]
    [InlineData("var o = { ['a']: class extends (class { static m = this.name }) { static n = this.name } }; [o.a.n, o.a.m].join()", "a,")]
    [InlineData("var o = { __proto__: { m() { return 1 } }, ['k']: class { static n = this.name }, z() { return super.m() } }; o.k.n", "k")]
    [InlineData("(class { static ['k'] = class { static n = this.name } }).k.n", "k")]
    [InlineData("new (class { ['k'] = class { static n = this.name } })().k.n", "k")]
    [InlineData("function* g() { return { [yield 1]: class { static n = this.name }, [yield 2]: class { static n = this.name } } } var i = g(); i.next(); i.next('a'); var o = i.next('b').value; [o.a.n, o.b.n].join()", "a,b")]
    public void A_Name_A_Computed_Key_Gives(string code, string expected) => Assert.Equal(expected, Run(code));

    [Theory]
    [InlineData("var o = { ['a']: class { static name() { } } }; typeof o.a.name", "function")]
    [InlineData("var o = { ['a']: class { static get name() { return 9 } } }; o.a.name", "9")]
    [InlineData("let C; C = class { static n = this.name; static name = 'x' }; [C.n, C.name].join()", "C,x")]
    [InlineData("let C; C = class { static name = '' }; '[' + C.name + ']'", "[]")]
    public void A_Static_Member_Called_Name_Replaces_It(string code, string expected) => Assert.Equal(expected, Run(code));

    [Theory]
    [InlineData("var f; [(f) = function () { }] = []; '[' + f.name + ']'")]
    [InlineData("var f; [((f)) = () => { }] = []; '[' + f.name + ']'")]
    [InlineData("var f; ({ a: (f) = class { } } = {}); '[' + f.name + ']'")]
    [InlineData("var f; (f) = class { static n = this.name }; '[' + f.n + ']'")]
    [InlineData("var o = {}; o.f = class { static n = this.name }; '[' + o.f.n + ']'")]
    [InlineData("var o = { __proto__: class { static n = this.name } }; '[' + o.n + ']'")]
    public void No_Name_Is_Given(string code) => Assert.Equal("[]", Run(code));

    private static string Run(string code)
    {
        using var context = new JSContext();
        return context.Eval(code).ToString();
    }
}
