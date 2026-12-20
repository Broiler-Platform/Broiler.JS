using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// The bindings names in direct eval code resolve to where a <c>with</c> statement stands around the eval call (ECMA-262 9.1.1.2,
/// 9.4.2 and 19.2.1.3), in a context with the default options and in a script host's.
/// </summary>
public class EvalInWithTests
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
    // The result, the object's property and the variable outside the with.
    [InlineData("eval('x')", "2|2|100")]
    [InlineData("eval('typeof x')", "number|2|100")]
    [InlineData("eval('x = 5')", "5|5|100")]
    [InlineData("eval('x += 5')", "7|7|100")]
    [InlineData("eval('x &&= 5')", "5|5|100")]
    [InlineData("eval('x++')", "2|3|100")]
    [InlineData("eval('[x] = [5]; x')", "5|5|100")]
    [InlineData("eval('[delete x, x].join()')", "true,100||100")]
    [InlineData("eval('(() => ++x)()')", "3|3|100")]
    [InlineData("eval(\"eval('x')\")", "2|2|100")]
    [InlineData("eval('with ({ y: 1 }) { x; }')", "2|2|100")]
    public void A_Name_In_Eval_Code_Is_Looked_Up_In_The_With_Before_A_Variable_Outside_It(string code, string expected)
    {
        foreach (var declaration in new[] { "var", "let" })
        {
            var start = $"(function () {{ {declaration} x = 100; var o = {{ x: 2 }}, r; with (o) {{ r = ";
            const string End = "; } return [r, o.x, x].join('|'); })()";

            Check(expected, start + code + End);
            Check(expected, $"{start}(() => {code})(){End}");
            Check(expected, $"{start}(function () {{ return (() => {code})(); }})(){End}");
            Check(expected, $"{start}(function () {{ with ({{}}) {{ return {code}; }} }})(){End}");
            Check(expected, $"{start}(function () {{ with ({{ x: 1, [Symbol.unscopables]: {{ x: true }} }}) {{ return {code}; }} }})(){End}");
        }
    }

    [Theory]
    // The result and the variable inside the with.
    [InlineData("eval('x')", "50|50")]
    [InlineData("eval('typeof x')", "number|50")]
    [InlineData("eval('x = 5')", "5|5")]
    [InlineData("eval('x += 5')", "55|55")]
    [InlineData("eval('x ??= 5')", "50|50")]
    [InlineData("eval('x++')", "50|51")]
    [InlineData("eval('[x] = [5]; x')", "5|5")]
    [InlineData("eval('delete x')", "false|50")]
    [InlineData("eval('(() => ++x)()')", "51|51")]
    [InlineData("eval(\"eval('x')\")", "50|50")]
    public void A_Variable_Inside_The_With_Hides_The_Object_From_Eval_Code(string code, string expected)
    {
        const string Start = "(function () { var x = 100, o = { x: 2 }, r; with (o) { r = ";
        const string End = "; } return [r, o.x, x].join('|'); })()";
        expected += "|2|100";

        Check(expected, $"{Start}(function () {{ var x = 50; return {code} + '|' + x; }})(){End}");
        Check(expected, $"{Start}(function (x) {{ return {code} + '|' + x; }})(50){End}");
        Check(expected, $"{Start}(() => {{ {{ let x = 50; return {code} + '|' + x; }} }})(){End}");
        Check(expected, $"{Start}(function () {{ var x = 50; return (() => {code})() + '|' + x; }})(){End}");
        Check(expected, $"{Start}(function () {{ var x = 50; with ({{ y: 1 }}) {{ return (() => {code})() + '|' + x; }} }})(){End}");
    }

    [Theory]
    // Between a variable an eval introduced, a block's and a second with object, the innermost is meant.
    [InlineData("(function () { with ({ x: 1 }) { return (function () { eval('var x = 3'); { let x = 4; return eval('x'); } })(); } })()", "4")]
    [InlineData("(function () { with ({ x: 1 }) { return (function () { eval('var x = 3'); with ({ x: 6 }) { return (() => eval('x'))(); } })(); } })()", "6")]
    [InlineData("(function () { with ({ x: 1 }) { return (function () { eval('var x = 3'); return [eval('x'), eval('delete x'), eval('x')].join(); })(); } })()", "3,true,1")]
    [InlineData("(function () { with ({ x: 1 }) { return (function () { var x = 3; return (function () { eval('var x = 4'); return [eval('x'), eval('delete x'), eval('x')].join(); })(); })(); } })()", "4,true,3")]
    [InlineData("(function () { with ({ x: 1 }) { return (function () { eval('var x = 4'); return (function () { var x = 3; return eval('x'); })(); })(); } })()", "3")]
    // So it is for an eval in eval code, where no with is around it.
    [InlineData("(function () { var r = eval(\"var x = 4; { let x = 7; eval('x') }\"); return [r, x].join(); })()", "7,4")]
    [InlineData("(function () { return eval(\"let x = 4; eval('x = 5'); x\"); })()", "5")]
    [InlineData("(function () { with ({}) { return (() => { var r = eval(\"eval('var x = 7'); x\"); var x; return r; })(); } })()", "7")]
    // A with of the eval code's own leaves a variable the code declares deletable.
    [InlineData("(function () { return eval('var y = 4; with ({}) { [delete y, typeof y].join(); }'); })()", "true,undefined")]
    // A constant and a binding before its declaration keep their errors, and a function its own name.
    [InlineData("(function () { with ({ x: 1 }) { return (function () { const x = 2; try { eval('x = 3'); } catch (e) { return e.name; } })(); } })()", "TypeError")]
    [InlineData("(function () { with ({ x: 1 }) { return (function () { try { eval('x = 3'); } catch (e) { return e.name; } let x = 2; })(); } })()", "ReferenceError")]
    [InlineData("(function () { with ({ g: 1 }) { return (function g() { return eval('typeof g'); })(); } })()", "function")]
    // A method of the object is called on it, and the object may have an `undefined`.
    [InlineData("(function () { with ({ m() { return this.k; }, k: 8 }) { return eval('m()') + eval('(() => m())()'); } })()", "16")]
    [InlineData("(function () { with ({ undefined: 8 }) { return eval('undefined'); } })()", "8")]
    // A block function eval code declares goes to the function's variable or parameter, not to the object.
    [InlineData("(function () { var x = 1, o = { x: 2 }; with (o) { eval('{ function x() {} }'); } return typeof x + o.x; })()", "function2")]
    [InlineData("(function (x) { var o = { x: 2 }; with (o) { eval('{ function x() {} }'); } return typeof x + o.x; })(1)", "function2")]
    // A class field's initializer and a loop's variable.
    [InlineData("(function () { with ({ x: 1 }) { class C { a = eval('x'); static b = (() => eval('x + 1'))(); } return [new C().a, C.b].join(); } })()", "1,2")]
    [InlineData("(function () { var r = []; with ({ x: 1 }) { for (let x of [5, 6]) r.push(eval('x'), eval('() => x')); } return r.map(v => typeof v == 'function' ? v() : v).join(); })()", "5,5,6,6")]
    // A caller's with is not around the eval, nor around a function's own variable.
    [InlineData("(function () { var f = function () { var x = 5; return eval('x'); }, o = { x: 1 }; with (o) { return [f(), o.x].join(); } })()", "5,1")]
    [InlineData("(function () { var f = function () { eval(''); var x = 5; return x; }, o = { x: 1 }; with (o) { return [f(), o.x].join(); } })()", "5,1")]
    // Global code does not see it.
    [InlineData("(function () { with ({ x: 1 }) { return (function () { var x = 3; return eval(`(0, eval)('typeof x')`); })(); } })()", "undefined")]
    public void A_Name_In_Eval_Code_Follows_The_Specification_Beside_A_With(string source, string expected)
        => Check(expected, source);

    [Theory]
    // The result, the object's property and the eval's variable, which stays undefined where the object has the name.
    [InlineData("var x = 4; x", "4|4|undefined")]
    [InlineData("var x = 4; typeof x", "number|4|undefined")]
    [InlineData("var x; x", "2|2|undefined")]
    [InlineData("var x; x = 4; x", "4|4|undefined")]
    [InlineData("var x = 4; x += 1; x", "5|5|undefined")]
    [InlineData("var x = 4; x ||= 9; x", "4|4|undefined")]
    [InlineData("var x = 4; x++; x", "5|5|undefined")]
    [InlineData("var x = 4; [x] = [8]; x", "8|8|undefined")]
    [InlineData("var { x } = { x: 4 }; x", "4|4|undefined")]
    [InlineData("for (var x of [1, 4]); x", "4|4|undefined")]
    [InlineData("for (var x in { k: 1 }); x", "k|k|undefined")]
    [InlineData("var x = 4; delete x", "true||undefined")]
    [InlineData("var x = 4; (() => x)()", "4|4|undefined")]
    [InlineData("var x = 4; (function () { eval(''); return x; })()", "4|4|undefined")]
    [InlineData("var x = 4; eval('x')", "4|4|undefined")]
    [InlineData("var x = 4; with ({ x: 9 }) { x; }", "9|4|undefined")]
    [InlineData("function x() {} typeof x", "number|2|function")]
    [InlineData("{ function x() {} } typeof x", "number|2|function")]
    // Its own block's, its functions' and a strict eval's variables are inside the with.
    [InlineData("let x = 4; x", "4|2|no")]
    [InlineData("'use strict'; var x = 4; x", "4|2|no")]
    [InlineData("(function () { var x = 4; return x; })()", "4|2|no")]
    public void A_Variable_Eval_Code_Declares_Is_Outside_The_With_Around_The_Call(string code, string expected)
    {
        var source = "var o = { x: 2 }, r; with (o) { r = eval(" + System.Text.Json.JsonSerializer.Serialize(code) + "); } var t; try { t = typeof x; if (t == 'undefined') x; } catch (e) { t = 'no'; }";
        Check(expected, $"(function () {{ {source} return [r, o.x, t].join('|'); }})()");
        Check(expected, $"{source} [r, o.x, t].join('|')");
    }

    [Theory]
    [InlineData("function () { return x; }", "7|7", "50|7")]
    [InlineData("function () { return typeof x; }", "number|7", "number|7")]
    [InlineData("function () { x = 5; return x; }", "5|5", "5|7")]
    [InlineData("function () { return x++; }", "7|8", "50|7")]
    [InlineData("function () { return x += 1; }", "8|8", "51|7")]
    [InlineData("() => x", "7|7", "50|7")]
    [InlineData("function () { return (() => x)(); }", "7|7", "50|7")]
    [InlineData("function () { return eval('x'); }", "7|7", "50|7")]
    [InlineData("function () { with ({ y: 1 }) { return x; } }", "7|7", "50|7")]
    [InlineData("function () { with ({ x: 9 }) { return x; } }", "9|7", "9|7")]
    [InlineData("function () { 'use strict'; return x; }", "7|7", "50|7")]
    [InlineData("function () { eval('var x = 70'); return x; }", "70|7", "70|7")]
    [InlineData("function (x = 30) { return eval('x'); }", "30|7", "30|7")]
    public void A_Function_Eval_Code_Creates_Closes_Over_The_With_And_The_Variables_Around_It(string function, string inObject, string inVariable)
    {
        var code = System.Text.Json.JsonSerializer.Serialize("(" + function + ")");
        foreach (var outer in new[] { "", "var x = 100; " })
        {
            void CheckCreatedBy(string expected, string statement)
                => Check(expected, $"(function () {{ {outer}var o = {{ x: 7 }}, f; {statement} return [f(), o.x].join('|'); }})()");

            CheckCreatedBy(inObject, $"with (o) {{ f = eval({code}); }}");
            CheckCreatedBy(inObject, $"with (o) {{ f = (() => eval({code}))(); }}");
            CheckCreatedBy(inObject, $"with ({{ x: 1 }}) with (o) with ({{}}) {{ f = eval({code}); }}");
            CheckCreatedBy(inObject, $"with ({{ x: 1 }}) {{ f = (function () {{ var x = 50; with (o) {{ return eval({code}); }} }})(); }}");
            CheckCreatedBy(inObject, $"with (o) {{ f = eval('eval(' + JSON.stringify({code}) + ')'); }}");

            CheckCreatedBy(inVariable, $"with (o) {{ f = (function () {{ var x = 50; return eval({code}); }})(); }}");
            CheckCreatedBy(inVariable, $"with (o) {{ f = (function (x) {{ return eval({code}); }})(50); }}");
            CheckCreatedBy(inVariable, $"with (o) {{ {{ let x = 50; f = eval({code}); }} }}");
            CheckCreatedBy(inVariable, $"with (o) {{ f = (function () {{ var x = 50; with ({{}}) {{ return eval({code}); }} }})(); }}");
            CheckCreatedBy(inVariable, $"with (o) {{ f = (function () {{ eval('var x = 50'); return eval({code}); }})(); }}");
            CheckCreatedBy(inVariable, $"with (o) {{ f = eval('let x = 50; ' + {code}); }}");
        }
    }

    [Theory]
    [InlineData("(function () { var f; with ({ x: 7 }) { f = (function () { var x = 50; return eval('(function () { return [delete x, x].join(); })'); })(); } return f(); })()", "false,50")]
    [InlineData("(function () { var f; with ({ x: 7 }) { f = (function () { eval('var x = 50'); return eval('(function () { return [delete x, x].join(); })'); })(); } return f(); })()", "true,7")]
    [InlineData("(function () { var f; with ({ x: 7 }) { f = (function () { const x = 50; return eval('() => { x = 3; }'); })(); } try { f(); } catch (e) { return e.name; } })()", "TypeError")]
    // Two functions share the variable.
    [InlineData("(function () { var f; with ({ x: 7 }) { f = (function () { var x = 50; return [eval('() => ++x'), () => x]; })(); } f[0](); return f[1](); })()", "51")]
    public void A_Function_Eval_Code_Creates_Keeps_The_Bindings_It_Closes_Over(string source, string expected)
        => Check(expected, source);

    [Theory]
    // The result and the object's property; the function's own arguments object stays.
    [InlineData("arguments", "7|7")]
    [InlineData("typeof arguments", "number|7")]
    [InlineData("arguments = 5", "5|5")]
    [InlineData("arguments += 1", "8|8")]
    [InlineData("arguments ||= 1", "7|7")]
    [InlineData("arguments++", "7|8")]
    [InlineData("([arguments] = [5], arguments)", "5|5")]
    [InlineData("delete arguments", "true|")]
    [InlineData("(() => arguments)()", "7|7")]
    [InlineData("eval('arguments')", "7|7")]
    public void Arguments_In_An_Arrow_That_Holds_An_Eval_Is_Looked_Up_In_The_With_Around_It(string expression, string expected)
    {
        const string Start = "(function () { var o = { arguments: 7 }, r; with (o) { r = ";
        const string End = "; } return [r, o.arguments, arguments.length].join('|'); })(1, 2)";
        foreach (var eval in new[] { "eval('')", "if (false) eval('')" })
        {
            Check(expected + "|2", $"{Start}(() => {{ {eval}; return {expression}; }})(){End}");
            Check(expected + "|2", $"{Start}(() => {{ {eval}; return (() => {{ {eval}; return {expression}; }})(); }})(){End}");
            Check(expected + "|2", $"{Start}(() => {{ with ({{}}) {{ {eval}; return {expression}; }} }})(){End}");
            Check(expected + "|2", $"{Start}(() => () => {{ {eval}; return {expression}; }})()(){End}");
        }
    }

    [Theory]
    [InlineData("arguments", "3")]
    [InlineData("arguments = 5", "5")]
    [InlineData("arguments++", "3")]
    [InlineData("[delete arguments, arguments]", "true,7")]
    [InlineData("(() => arguments)()", "3")]
    [InlineData("eval('arguments')", "3")]
    public void Arguments_An_Eval_Introduces_In_An_Arrow_Hides_The_With_Around_It(string expression, string expected)
        => Check(expected + "|7|2", $"(function () {{ var o = {{ arguments: 7 }}, r; with (o) {{ r = (() => {{ eval('var arguments = 3'); return {expression}; }})(); }} return [r, o.arguments, arguments.length].join('|'); }})(1, 2)");

    [Theory]
    // An ordinary function has its own, so a with around it has no part.
    [InlineData("return arguments.length", "1|7")]
    [InlineData("return typeof arguments", "object|7")]
    [InlineData("return delete arguments", "false|7")]
    [InlineData("return eval('arguments.length')", "1|7")]
    [InlineData("eval(''); return arguments.length", "1|7")]
    [InlineData("return (() => { eval(''); return arguments.length; })()", "1|7")]
    [InlineData("with ({}) { return arguments.length; }", "1|7")]
    [InlineData("return (function (a = eval('arguments.length')) { return a; })(undefined)", "1|7")]
    [InlineData("with ({ arguments: 9 }) { return arguments; }", "9|7")]
    public void Arguments_In_A_Function_Inside_A_With_Is_Its_Own(string body, string expected)
        => Check(expected, $"(function () {{ var o = {{ arguments: 7 }}; with (o) {{ return (function () {{ {body}; }})(1) + '|' + o.arguments; }} }})()");

    [Theory]
    [InlineData("(function () { let x = 100; (function () { eval(\"var x = 4; eval('x')\"); })(); return x; })()", "100")]
    [InlineData("(function () { let x = 100; (function () { eval('var x = 4; with ({}) { x; }'); })(); return x; })()", "100")]
    [InlineData("(function () { let x = 100; with ({}) { (function x() { return eval('typeof x'); })(); } return x; })()", "100")]
    public void Eval_Code_Leaves_A_Variable_Outside_Another_Of_Its_Name_Alone(string source, string expected)
        => Check(expected, source);
}
