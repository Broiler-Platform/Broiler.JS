using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// A direct eval in class code. All parts of a class are strict mode code (ECMA-262 11.2.2), so the eval code is strict too, in a
/// field's initializer and in a computed key as in a method. It ran as sloppy code there.
/// </summary>
public class ClassCodeEvalTests
{
    [Theory]
    // A variable of the eval code stays in it.
    [InlineData("class A { v = (eval('var x1 = 7'), typeof x1) } new A().v", "undefined")]
    [InlineData("class A { v = eval('var x2 = 7') } new A(); typeof x2", "undefined")]
    [InlineData("class A { v = (eval('function g1() {}'), typeof g1) } new A().v", "undefined")]
    [InlineData("class A { static v = (eval('var x3 = 7'), typeof x3) } A.v", "undefined")]
    [InlineData("class A { #v = (eval('var x4 = 7'), typeof x4); g() { return this.#v } } new A().g()", "undefined")]
    [InlineData("class A { accessor v = (eval('var x5 = 7'), typeof x5) } new A().v", "undefined")]
    [InlineData("class A { constructor(p) {} v = (eval('var x6 = 7'), typeof x6) } new A().v", "undefined")]
    [InlineData("class B {} class A extends B { v = (eval('var x7 = 7'), typeof x7) } new A().v", "undefined")]
    [InlineData("class A { v = eval('eval(\"var x8 = 1\"); typeof x8') } new A().v", "undefined")]
    [InlineData("class A { [(eval('var x9 = 1'), typeof x9)] = 1 } Object.keys(new A())[0]", "undefined")]
    [InlineData("class A { static [(eval('var xa = 1'), typeof xa)]() {} } typeof A.undefined", "function")]
    [InlineData("var B = class {}; class A extends (eval('var xb = 1'), B) {} typeof xb", "undefined")]
    [InlineData("(function () { class A { v = (eval('var xc = 1'), typeof xc) } return new A().v })()", "undefined")]
    [InlineData("eval('class A { v = (eval(\"var xd = 1\"), typeof xd) } new A().v')", "undefined")]
    // A function of the eval code is strict.
    [InlineData("class A { v = eval('(function () { return typeof this })()') } new A().v", "undefined")]
    [InlineData("class A { [eval('(function () { return typeof this })()')] = 1 } Object.keys(new A())[0]", "undefined")]
    // Errors of strict code.
    [InlineData("class A { v = eval('undeclared1 = 1') } new A()", "ReferenceError")]
    [InlineData("class A { [eval('undeclared2 = 1')] = 1 }", "ReferenceError")]
    [InlineData("class A { v = eval('with ({}) {}') } new A()", "SyntaxError")]
    [InlineData("class A { v = eval('010') } new A()", "SyntaxError")]
    [InlineData("class A { v = eval('var q = 1; delete q') } new A()", "SyntaxError")]
    [InlineData("class A { [eval('with ({}) {}')] = 1 }", "SyntaxError")]
    // They were so before.
    [InlineData("class A { m() { eval('var y1 = 7'); return typeof y1 } } new A().m()", "undefined")]
    [InlineData("class A { static { eval('var y2 = 7'); A.r = typeof y2 } } A.r", "undefined")]
    [InlineData("class A { v = () => { eval('var y3 = 7'); return typeof y3 } } new A().v()", "undefined")]
    // The code around the class keeps its own strictness.
    [InlineData("class A { [eval('1')] = eval('2') } eval('var z1 = 7'); typeof z1", "number")]
    [InlineData("(function () { class A { v = eval('1') } eval('var z2 = 7'); return typeof z2 })()", "number")]
    [InlineData("var r; with ({ z3: 1 }) { class A { ['a'] = 1 } r = z3 } r + (function () { return typeof this })()", "1object")]
    [InlineData("try { (class extends (function () { throw 1 })() {}) } catch (e) {} eval('var z4 = 7'); typeof z4", "number")]
    public void An_Eval_In_Class_Code_Is_Strict(string source, string expected)
    {
        using var context = new JSContext();
        var quoted = System.Text.Json.JsonSerializer.Serialize(source);
        Assert.Equal(expected, context.Eval($"var result; try {{ result = String((0, eval)({quoted})) }} catch (e) {{ result = e.name }} result").ToString());
    }

    // Without an eval, class code in a sloppy function: what an assignment to no variable does, and a name whose `with` object loses
    // it while it is looked up (ECMA-262 9.1.1.2.5 and 9.1.1.2.6). Node 22 gives `undefined` for the second, in a method too.
    [Theory]
    [InlineData("class A { [undeclared3 = 1] = 1 }", "ReferenceError")]
    [InlineData("with (vanishing()) { class A { [x] = 1 } }", "ReferenceError")]
    [InlineData("with (vanishing()) { class A { v = x } new A() }", "ReferenceError")]
    [InlineData("with (vanishing()) { class A { [x = 5] = 1 } }", "ReferenceError")]
    [InlineData("with (vanishing()) { class A { m() { return x } } new A().m() }", "ReferenceError")]
    [InlineData("with (vanishing()) { String(x) }", "undefined")]
    [InlineData("with (vanishing()) { class A { ['a'] = 1 } String(x) }", "undefined")]
    public void A_Name_In_Class_Code_Is_A_Strict_Reference(string source, string expected)
        => An_Eval_In_Class_Code_Is_Strict("function vanishing() { return { x: 1, get [Symbol.unscopables]() { delete this.x } } } " + source, expected);
}
