using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The binding a name resolves to inside a <c>with</c> statement (ECMA-262 9.1.1.2, 14.3.2.1 and 14.11), in a context with the
/// default options and in a script host's.
/// </summary>
public class WithNameResolutionTests
{
    private static void Check(string expected, string source)
    {
        foreach (var scriptHost in new[] { false, true })
        {
            using var context = new JSContext(options: new JSContextOptions { ScriptHostMode = scriptHost });
            Assert.Equal(expected, context.Eval(source).ToString());
        }
    }

    [Theory]
    // The initializer writes a property of the with object; the declaration stores into the variable.
    [InlineData("x++", "20,x,21")]
    [InlineData("++x", "21,x,21")]
    [InlineData("(x = 5)", "5,x,5")]
    [InlineData("(x += 5)", "25,x,25")]
    [InlineData("(x &&= 5)", "5,x,5")]
    [InlineData("(x = 5, x + 1)", "6,x,5")]
    [InlineData("[x] = [5]", "5,x,5")]
    [InlineData("typeof (x = 5)", "number,x,5")]
    [InlineData("f(x++)", "40,x,21")]
    [InlineData("x-- + x--", "39,x,18")]
    [InlineData("y++", "1,x,20")]
    [InlineData("m()", "20,x,20")]
    // It writes none.
    [InlineData("x", "20,x,20")]
    [InlineData("(o.x++, 3)", "3,x,21")]
    public void A_Var_Initializer_In_A_With_Stores_Into_The_Variable(string initializer, string expected)
    {
        const string Declarations = "var o = { x: 20 }, p = { y: 1, m() { return o.x; } }; function f(v) { return v * 2; } ";
        const string Result = " [a, Object.keys(o), o.x].join()";

        Check(expected, $"(function () {{ {Declarations} with (p) with (o) {{ var a = {initializer}; }} return {Result}; }})()");
        Check(expected, $"(function () {{ {Declarations} with (o) with (p) {{ var a = {initializer}; }} return {Result}; }})()");
        Check(expected, $"(function () {{ {Declarations} with (p) with (o) {{ for (var a = {initializer}; ;) break; }} return {Result}; }})()");
        Check(expected, $"{Declarations} with (p) with (o) {{ var a = {initializer}; }} {Result}");
    }

    [Theory]
    // The object has a property of the declared name: the reference is resolved to it before the initializer runs.
    [InlineData("(function () { var o = { x: 20, a: 1 }; with (o) { var a = x++; } return [typeof a, o.a, o.x].join(); })()", "undefined,20,21")]
    [InlineData("(function () { var o = { x: 20, a: 1 }, p = { x: 30 }; with (o) with (p) { var a = x++; } return [typeof a, o.a, o.x, p.x, Object.keys(p)].join(); })()", "undefined,30,20,31,x")]
    // The object has it and @@unscopables blocks it.
    [InlineData("(function () { var o = { x: 20, a: 1, [Symbol.unscopables]: { a: true } }; with (o) { var a = x++; } return [a, o.a, o.x].join(); })()", "20,1,21")]
    [InlineData("(function () { var o = { x: 20, [Symbol.unscopables]: { x: true } }, x = 3; with (o) { var a = x++; } return [a, x, o.x, Object.keys(o)].join(); })()", "3,4,20,x")]
    // Each declarator keeps its own reference.
    [InlineData("(function () { var o = { x: 20 }, p = { y: 1 }; with (p) with (o) { var a = x++, b = y++, c = (x = y); } return [a, b, c, Object.keys(o), Object.keys(p)].join(); })()", "20,1,2,x,y")]
    // The with statement is inside another function's with, and the variable is that inner function's.
    [InlineData("(function () { var o = { x: 20 }; with (o) { return (function () { var a = x++; return [a, Object.keys(o), o.x].join(); })(); } })()", "20,x,21")]
    [InlineData("(function () { var o = { x: 20 }; with (o) { return (function () { with ({ z: 1 }) { var a = x++ + z++; } return [a, Object.keys(o), o.x].join(); })(); } })()", "21,x,21")]
    public void A_Var_Declaration_In_A_With_Keeps_The_Reference_It_Resolved(string source, string expected)
        => Check(expected, source);

    [Theory]
    [InlineData("return [x, typeof x].join()", "1,number")]
    [InlineData("x = 2; return x", "2")]
    [InlineData("x += 2; return x", "3")]
    [InlineData("x &&= 4; return x", "4")]
    [InlineData("x ??= 4; return x", "1")]
    [InlineData("x = x++ + ++x; return x", "4")]
    [InlineData("return [x++, x, --x, x].join()", "1,2,1,1")]
    [InlineData("return [delete x, x].join()", "false,1")]
    [InlineData("[x] = [5]; return x", "5")]
    [InlineData("({ x } = { x: 5 }); return x", "5")]
    [InlineData("return (() => { x++; return x; })()", "2")]
    [InlineData("x = [x] = [5]; return String(x)", "5")]
    public void A_Variable_Hides_The_Objects_Of_The_With_Statements_Outside_Its_Scope(string body, string expected)
    {
        foreach (var declaration in new[] { "(function () { var x = 1;", "(function () { let x = 1;", "(function (x = 1) {", "(function () { { let x = 1;", "(function () { for (let x = 1; ;) {" })
        {
            var close = declaration.Contains("{ {") || declaration.Contains("for") ? "} }" : "}";
            Check(expected + "|7", $"(function () {{ var o = {{ x: 7 }}; with (o) {{ return {declaration} with ({{ y: 0 }}) {{ {body}; }} {close})() + '|' + o.x; }} }})()");
            Check(expected + "|7", $"(function () {{ var o = {{ x: 7 }}; with (o) {{ return {declaration} with ({{}}) with ({{ x: 0, [Symbol.unscopables]: {{ x: true }} }}) {{ {body}; }} {close})() + '|' + o.x; }} }})()");
        }
    }

    [Theory]
    [InlineData("class { constructor() { this.f = x; } }")]
    [InlineData("class { f = x; }")]
    [InlineData("class { f = x; constructor() {} }")]
    [InlineData("class extends Object { f = x; }")]
    public void A_Class_Constructor_Keeps_The_With_Object_Around_It(string declaration)
    {
        Check("7,7", $"(function () {{ var C; with ({{ x: 7 }}) {{ C = {declaration}; }} return [new C().f, new (class extends C {{}})().f].join(); }})()");
        Check("7,7", $"(function () {{ var C; eval(''); with ({{ x: 7 }}) {{ C = {declaration}; }} return [new C().f, new (class extends C {{}})().f].join(); }})()");
    }

    [Theory]
    // A with object between the reference and the variable still has the name first.
    [InlineData("(function () { var o = { x: 7 }, p = { x: 8 }; with (o) { (function () { var x = 1; with (p) with ({}) { x++; } })(); } return [o.x, p.x].join(); })()", "7,9")]
    [InlineData("(function () { var o = { x: 7 }, p = { x: 8 }; with (o) { return (function () { var x = 1; with (p) { return [delete x, x, o.x].join(); } })(); } })()", "true,1,7")]
    // The function that declares the variable stands between the two, or the variable is called.
    [InlineData("(function () { with ({ x: 7 }) { return (function () { var x = 1; return (function () { with ({}) { return x; } })(); })(); } })()", "1")]
    [InlineData("(function () { with ({ x: 7 }) { var f = (function () { var x = 1; with ({}) { return () => ++x; } })(); return [f(), f(), x].join(); } })()", "2,3,7")]
    [InlineData("(function () { with ({ f() { return 7; } }) { return (function () { function f() { 'use strict'; return [1, this].join(); } with ({}) { return f(); } })(); } })()", "1,")]
    [InlineData("(function () { var p = { f() { return this === p; } }; with ({ f: 1 }) { return (function () { var f; with (p) { return f(); } })(); } })()", "true")]
    // A var declared there is the function's own.
    [InlineData("(function () { var o = { x: 7 }; with (o) { return (function () { with ({}) { var x = 5; } return x; })() + ',' + o.x; } })()", "5,7")]
    // A constant and a binding before its declaration keep their errors.
    [InlineData("(function () { with ({ x: 7 }) { return (function () { const x = 1; with ({}) { try { x = 2; } catch (e) { return e.name + x; } } })(); } })()", "TypeError1")]
    [InlineData("(function () { with ({ x: 7 }) { return (function () { try { with ({}) { x; } } catch (e) { return e.name; } let x = 1; })(); } })()", "ReferenceError")]
    // A logical assignment that does not assign leaves a setter alone.
    [InlineData("(function () { var n = 0, x; with ({ get x() { return 1; }, set x(v) { n++; } }) { x ||= 2; x ??= 2; } return n; })()", "0")]
    // A variable a direct eval introduced outside the function that has its own.
    [InlineData("(function () { eval('var x=9'); var r = (function () { var x = 1; with ({}) { return x; } })(); return r; })()", "1")]
    public void A_Name_Is_Looked_Up_In_The_With_Objects_Inside_Its_Scope_Only(string source, string expected)
        => Check(expected, source);

    [Theory]
    [InlineData("return [x, typeof x].join()", "5,number")]
    [InlineData("x = 6; return x", "6")]
    [InlineData("x += 1; return x", "6")]
    [InlineData("x &&= 6; return x", "6")]
    [InlineData("x ??= 6; return x", "5")]
    [InlineData("return [x++, x, --x, x].join()", "5,6,5,5")]
    [InlineData("[x] = [6]; return x", "6")]
    [InlineData("return eval('x')", "5")]
    [InlineData("eval('x++'); return x", "6")]
    [InlineData("return (() => { x++; return x; })()", "6")]
    [InlineData("return (function () { 'use strict'; x++; return typeof x + x; })()", "number6")]
    [InlineData("with ({ y: 1 }) { x++; return x; }", "6")]
    [InlineData("with ({ x: 1, [Symbol.unscopables]: { x: true } }) { x++; return x; }", "6")]
    [InlineData("return (function () { with ({}) { x++; return x; } })()", "6")]
    public void A_Name_A_Direct_Eval_Introduces_Hides_The_Objects_Of_The_With_Statements_Outside_Its_Function(string body, string expected)
    {
        foreach (var outer in new[] { "", "var x = 1; ", "let x = 1; " })
        {
            var result = expected + "|7|" + (outer.Length == 0 ? "undefined" : "1");
            // In a function and an arrow, in a parameter list, under a second with object, and where that one is blocked.
            Check(result, $"(function () {{ {outer}var o = {{ x: 7 }}; with (o) {{ var r = (function () {{ eval('var x = 5'); {body}; }})(); }} return [r, o.x, typeof x == 'undefined' ? 'undefined' : x].join('|'); }})()");
            Check(result, $"(function () {{ {outer}var o = {{ x: 7 }}; with (o) {{ var r = (() => {{ eval('var x = 5'); {body}; }})(); }} return [r, o.x, typeof x == 'undefined' ? 'undefined' : x].join('|'); }})()");
            Check(result, $"(function () {{ {outer}var o = {{ x: 7 }}; with (o) {{ var r = (function (p = eval('var x = 5')) {{ {body}; }})(); }} return [r, o.x, typeof x == 'undefined' ? 'undefined' : x].join('|'); }})()");
            Check(result, $"(function () {{ {outer}var o = {{ x: 7 }}; with ({{ x: 8 }}) with (o) with ({{}}) {{ var r = (function () {{ eval('var x = 5'); {body}; }})(); }} return [r, o.x, typeof x == 'undefined' ? 'undefined' : x].join('|'); }})()");
            Check(result, $"(function () {{ {outer}var o = {{ x: 7, [Symbol.unscopables]: {{ x: true }} }}; with (o) {{ var r = (function () {{ eval('var x = 5'); {body}; }})(); }} return [r, o.x, typeof x == 'undefined' ? 'undefined' : x].join('|'); }})()");
        }
    }

    [Theory]
    // The eval does not run, runs later, or introduces another name: the object outside the function has the name.
    [InlineData("if (false) eval('var x = 5'); x++; return x", "8|8")]
    [InlineData("var r = [x++, x]; eval('var x = 5'); return r.concat(x).join()", "7,8,5|8")]
    [InlineData("eval('var y = 5'); x += 1; return x + y", "13|8")]
    [InlineData("eval('x = 5'); return x", "5|5")]
    [InlineData("eval(''); return delete x", "true|undefined")]
    // A with object inside the function comes first.
    [InlineData("eval('var x = 5'); with ({ x: 9 }) { x++; return x; }", "10|7")]
    [InlineData("eval('var x = 5'); var p = { x: 9 }; with (p) { delete x; x++; } return [x, p.x].join()", "6,|7")]
    // Deleting the eval's variable uncovers the object's property.
    [InlineData("eval('var x = 5'); return [delete x, x, delete x, typeof x].join()", "true,7,true,undefined|undefined")]
    [InlineData("eval('var x = 5'); with ({}) { return [delete x, x].join(); }", "true,7|7")]
    // A function, its declaration and its call.
    [InlineData("eval('function x() { return this === undefined || this === globalThis; }'); return x()", "true|7")]
    // The reference is resolved before a right side whose eval introduces the name.
    [InlineData("x = (eval('var x = 5'), 6); return x", "5|6")]
    [InlineData("x += (eval('var x = 5'), 6); return x", "5|13")]
    public void A_Name_Names_The_Object_Outside_While_No_Eval_Has_Introduced_It(string body, string expected)
        => Check(expected, $"(function () {{ var o = {{ x: 7 }}; with (o) {{ var r = (function () {{ {body}; }})(); }} return r + '|' + o.x; }})()");

    [Theory]
    // A closure keeps the variable after the function that ran the eval has returned, whenever the eval ran.
    [InlineData("(function () { var o = { x: 7 }; with (o) { var f = (function () { eval('var x = 5'); return () => ++x; })(); } return [f(), f(), o.x].join(); })()", "6,7,7")]
    [InlineData("(function () { var o = { x: 7 }; with (o) { var f = (function () { var g = () => ++x; eval('var x = 5'); return g; })(); } return [f(), f(), o.x].join(); })()", "6,7,7")]
    [InlineData("(function () { var x = 1; with ({}) { var f = (function () { eval('var x = 5'); return () => ++x; })(); } return [f(), f(), x].join(); })()", "6,7,1")]
    [InlineData("(function () { var x = 1; var f = (function () { eval('var x = 5'); with ({ y: 1 }) { return () => ++x; } })(); return [f(), f(), x].join(); })()", "6,7,1")]
    [InlineData("(function () { var x = 1; var f = (function () { eval('var x = 5'); return () => { with ({ y: 1 }) { return ++x; } }; })(); return [f(), f(), x].join(); })()", "6,7,1")]
    [InlineData("(function () { with ({ x: 7 }) { var f = (function () { eval('var x = 5'); return () => [delete x, x]; })(); } return f().join(); })()", "true,7")]
    [InlineData("(function () { with ({ x: 7 }) { return [1, 2].map((function () { eval('var x = 5'); return () => x; })()).join(); } })()", "5,5")]
    // A variable between the function and the with object, whether or not the eval introduces the name.
    [InlineData("(function () { with ({ x: 7 }) { return (function () { var x = 1; return (function () { eval('var x = 5'); x++; return x; })() + ',' + x; })() + ',' + x; } })()", "6,1,7")]
    [InlineData("(function () { with ({ x: 7 }) { return (function () { var x = 1; return (function () { eval(''); with ({}) { x++; return x; } })() + ',' + x; })() + ',' + x; } })()", "2,2,7")]
    [InlineData("(function () { with ({ x: 7 }) { return (function () { var x = 1; with ({}) { return (function () { eval(''); return [delete x, x++, x].join(); })(); } })() + ',' + x; } })()", "false,1,2,7")]
    // A variable inside a function whose eval introduced the name, read after that function has returned.
    [InlineData("(function () { var f = (function () { eval('var x = 9'); return function () { var x = 1; with ({}) { return x; } }; })(); return f(); })()", "1")]
    // A generator's own eval.
    [InlineData("(function () { var o = { x: 7 }; with (o) { var g = (function* () { eval('var x = 5'); yield x; x++; yield x; })(); } return [...g].join() + ',' + o.x; })()", "5,6,7")]
    // A parameter whose name an eval declares, read after its function has returned.
    [InlineData("(function (x) { with ({}) { var f = () => x; } eval('var x = 5'); x = 6; return f; })(4)()", "6")]
    // A with statement leaves the eval's variable its value, where a reference outside it made a shadow for the name.
    [InlineData("(function () { var x = 100; return (function () { eval('var x = 1'); x++; with ({}) { var r = x; } return [r, x].join(); })() + ',' + x; })()", "2,2,100")]
    // An unrelated function called from inside keeps its own names.
    [InlineData("var x = 3; function read() { return x; } (function () { with ({ y: 1 }) { return (function () { eval('var x = 5'); return (() => read() + ',' + x)(); })(); } })()", "3,5")]
    public void A_Name_Beside_A_Direct_Eval_And_A_With_Follows_The_Specification(string source, string expected)
        => Check(expected, source);

    [Theory]
    [InlineData("(function () { var x = 1; return (function () { eval('var x = 5'); return [delete x, x].join(); })(); })()", "true,1")]
    [InlineData("(function () { var x = 1; return (function () { eval(''); return [delete x, x].join(); })(); })()", "false,1")]
    [InlineData("(function () { var x = 1; return (function (x) { eval(''); return [delete x, x].join(); })(2); })()", "false,2")]
    public void A_Variable_A_Direct_Eval_Introduced_Is_Deleted_And_The_One_It_Hid_Is_Not(string source, string expected)
        => Check(expected, source);
}
