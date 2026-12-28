using Broiler.JavaScript.BuiltIns.Function;
using Broiler.JavaScript.BuiltIns.Null;
using Broiler.JavaScript.Engine;
using Broiler.JavaScript.Runtime;
using Broiler.JavaScript.Storage;

namespace Broiler.JavaScript.Integration.Tests;

// ECMA-262 B.3.6: an object with an [[IsHTMLDDA]] slot is undefined to typeof, to a condition and to `==`, and the object it is
// to everything else (test262's emulates-undefined tests).
public class HtmlDdaTests
{
    private static string Eval(string expression)
    {
        using var context = new JSContext();
        context[KeyStrings.GetOrCreate("all")] = new JSHtmlDdaFunction(static (in Arguments a) => JSNull.Value, "all");
        context[KeyStrings.GetOrCreate("other")] = new JSHtmlDdaFunction(static (in Arguments a) => JSNull.Value);
        return context.Eval("String((() => { " + (expression.Contains("return") ? expression : "return " + expression + ";") + " })())").ToString();
    }

    [Theory]
    [InlineData("typeof all", "undefined")]
    [InlineData("var t = typeof all; return t === 'undefined'", "true")]
    [InlineData("typeof all === 'undefined'", "true")]
    [InlineData("typeof all == 'undefined'", "true")]
    [InlineData("typeof all !== 'undefined'", "false")]
    [InlineData("typeof all === 'function'", "false")]
    [InlineData("typeof all !== 'function'", "true")]
    [InlineData("typeof all === 'object'", "false")]
    [InlineData("[typeof undefined === 'undefined', typeof null === 'undefined', typeof {} === 'undefined', typeof (() => 1) === 'function']", "true,false,false,true")]
    public void Typeof(string expression, string expected) => Assert.Equal(expected, Eval(expression));

    [Theory]
    [InlineData("[all == null, null == all, all == undefined, undefined == all, all == all]", "true,true,true,true,true")]
    [InlineData("[all != null, null != all, all != undefined, undefined != all]", "false,false,false,false")]
    [InlineData("[all == other, all == 0, all == false, all == '', all == {}]", "false,false,false,false,false")]
    [InlineData("[all === null, all === undefined, undefined === all, all === all]", "false,false,false,true")]
    [InlineData("[Object.is(all, undefined), [undefined].includes(all), [all].indexOf(undefined)]", "false,false,-1")]
    [InlineData("switch (all) { case undefined: return 1; case null: return 2; case all: return 3; }", "3")]
    public void Equality(string expression, string expected) => Assert.Equal(expected, Eval(expression));

    [Theory]
    [InlineData("[!all, !!all, all ? 1 : 2, Boolean(all)]", "true,false,2,false")]
    [InlineData("if (all) return 'true'; return 'false'", "false")]
    [InlineData("[(all || 2), (all && 2) === all, [all].filter(x => x).length]", "2,true,0")]
    public void Condition(string expression, string expected) => Assert.Equal(expected, Eval(expression));

    // ??, ?. and defaults ask for undefined itself, and the object can be called and have properties.
    [Theory]
    [InlineData("[(all ?? 2) === all, ((x = 2) => x)(all) === all, (([x = 2]) => x)([all]) === all]", "true,true,true")]
    [InlineData("var x = all; x ??= 2; return x === all", "true")]
    [InlineData("[all(), all?.(), all?.name, all.length]", ",,all,0")]
    [InlineData("all.p = 1; return [all.p, 'p' in all, all instanceof Function, Object.getPrototypeOf(all) === Function.prototype]", "1,true,true,true")]
    [InlineData("[Object.prototype.toString.call(all), Reflect.apply(all, null, []), typeof Object(all)]", "[object Function],,undefined")]
    [InlineData("try { new all; } catch (e) { return e.name; }", "TypeError")]
    [InlineData("try { return Array.from({ [Symbol.iterator]: all }); } catch (e) { return e.name; }", "TypeError")]
    public void OtherwiseAnObject(string expression, string expected) => Assert.Equal(expected, Eval(expression));

    // FromPropertyDescriptor gives a proxy's trap booleans (6.2.6.4), which test262's staging/sm/Reflect/defineProperty.js reads.
    [Fact]
    public void DefinePropertyTrapIsGivenBooleans()
        => Assert.Equal("{\"value\":null,\"writable\":true,\"enumerable\":false,\"configurable\":true}", Eval("""
            var seen;
            Reflect.defineProperty(new Proxy({}, { defineProperty(t, k, d) { seen = JSON.stringify(d); } }), 'p',
                { configurable: 17, enumerable: undefined, writable: 'x', value: null });
            return seen
            """));
}
