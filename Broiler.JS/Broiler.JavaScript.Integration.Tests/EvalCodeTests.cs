using Broiler.JavaScript.Engine;

namespace Broiler.JavaScript.Integration.Tests;

/// <summary>
/// Eval code and the calls that run it. The call, the code's validating parse and the scans over it are read from the shared
/// library's tree (milestone SJL-15.5, commit 8a), which moved none of these answers.
/// </summary>
public class EvalCodeTests
{
    // The variables and the lexical names eval code declares, and those of its caller it reaches (ECMA-262 19.2.1.3).
    [Theory]
    [InlineData("""log(eval("var a=1,b=2;a+b"),a,b)""", "3 1 2")]
    [InlineData("""eval("var d1=1");log(delete d1,typeof d1)""", "true undefined")]
    [InlineData("""eval("let l1=1");log(typeof l1)""", "undefined")]
    [InlineData("""eval("const c1=1;log(c1)");log(typeof c1)""", "1|undefined")]
    [InlineData("""let L=1;try{eval("var L=2")}catch(e){log(e.name)}log(L)""", "SyntaxError|1")]
    [InlineData("""(function(){try{throw 1}catch(e){eval("var e=2");log(e)}log(e)})()""", "2|undefined")]
    [InlineData("""(function(){for(let i=0;i<2;i++)eval("log(i)")})()""", "0|1")]
    [InlineData("""(function(){for(let i=0;i<2;i++)eval("var v"+i+"="+i);log(v0+v1)})()""", "1")]
    [InlineData("""(function(){eval("for(let i=0,j=5;i<1;i++){log(i+j)}")})()""", "5")]
    [InlineData("""(function(){"use strict";eval("var k=1");log(typeof k)})()""", "undefined")]
    [InlineData("""(0,eval)("'use strict';var gs=1");log(typeof gs)""", "undefined")]
    [InlineData("""(function(){var a=1;eval("var a=2");log(a)})()""", "2")]
    [InlineData("""var a=0;(function(){var g=()=>a;eval("var a=2");log(g())})()""", "2")]
    [InlineData("""var a=0;(function(s){eval(s);for(a of [4]);log(a)})("var a=2");log(a)""", "4|0")]
    [InlineData("""(function(){with({b:1}){eval("var b=2");log(b)}log(b)})()""", "2|undefined")]
    [InlineData("""(function(){var o={b:1};with(o){eval("function b(){}");log(typeof b)}log(o.b,typeof b)})()""", "number|1 function")]
    [InlineData("""(function(){let c=1;let f=()=>eval("c++");f();log(c)})()""", "2")]
    [InlineData("""eval("var cc=1;(function(){cc=2})();log(cc)");log(cc)""", "2|2")]
    [InlineData("""(function(){eval("class K{static s=1}");log(typeof K)})()""", "undefined")]
    [InlineData("""(function(){eval("using1=1");log(using1)})()""", "1")]
    public void Its_Own_Scope(string source, string expected) => Assert.Equal(expected, Run(source));

    // What a block function in eval code sets outside its block (Annex B.3.2.3), the caller's bindings among those that stop it.
    [Theory]
    [InlineData("""eval("{function f(){return 1}}"); log(typeof f)""", "function")]
    [InlineData("""eval("let f=1;{function f(){return 1}}log(typeof f)"); log(typeof f)""", "number|undefined")]
    [InlineData("""eval("{let f=1;{function f(){}}}"); log(typeof f)""", "undefined")]
    [InlineData("""(function(){eval("{function f(){return 1}}"); log(typeof f)})()""", "function")]
    [InlineData("""(function(){let f=1;try{eval("{function f(){return 1}}");}catch(e){log(e.name)} log(typeof f)})()""", "number")]
    [InlineData("""(function(){try{throw 1}catch(f){eval("{function f(){return 1}}"); log(typeof f)} log(typeof f)})()""", "number|function")]
    [InlineData("""let g=1; eval("{function g(){return 1}}"); log(typeof g)""", "number")]
    [InlineData("""(function(){"use strict"; eval("{function f(){return 1}}"); log(typeof f)})()""", "undefined")]
    [InlineData("""eval("switch(1){case 1:function f(){return 1}} log(typeof f)")""", "function")]
    [InlineData("""eval("let f;if(1)function f(){} log(typeof f)")""", "undefined")]
    [InlineData("""eval("try{throw 1}catch(f){{function f(){}}} log(typeof f)")""", "function")]
    [InlineData("""eval("try{throw [1]}catch([f]){{function f(){}}} log(typeof f)")""", "undefined")]
    [InlineData("""(()=>{eval("{function f(){return 3}}"); log(f())})()""", "3")]
    [InlineData("""eval("var f=1;{function f(){return 2}} log(typeof f)")""", "function")]
    [InlineData("""(0,eval)("let f=2;{function f(){return 1}} log(typeof f)")""", "number")]
    [InlineData("""eval("{ {function f(){return 1}} let f=2; log(f)}"); log(typeof f)""", "2|undefined")]
    [InlineData("""(function(){{let f=1; try{eval("{function f(){}}");}catch(e){log(e.name)} log(typeof f)} log(typeof f)})()""", "number|undefined")]
    public void A_Block_Functions_Copy_Out(string source, string expected) => Assert.Equal(expected, Run(source));

    // The caller's `arguments` beside a `with`, which eval code that writes or binds the name, in an arrow too, finds another way.
    [Theory]
    [InlineData("""(function(){eval("(()=>{arguments=4})()"); log(arguments)})(2)""", "4")]
    [InlineData("""(function(){with({}){eval("arguments=5")} log(arguments)})(2)""", "5")]
    [InlineData("""(function(){with({arguments:7}){eval("arguments=5");log(arguments)} log(typeof arguments)})(2)""", "5|object")]
    [InlineData("""(function(){with({}){eval("arguments++")} log(String(arguments))})(2)""", "NaN")]
    [InlineData("""(function(){with({}){eval("[arguments]=[6]")} log(arguments)})(2)""", "6")]
    [InlineData("""(function(){with({}){eval("({arguments}={arguments:6})")} log(arguments)})(2)""", "6")]
    [InlineData("""(function(){with({}){eval("({x:[arguments]}={x:[6]})")} log(arguments)})(2)""", "6")]
    [InlineData("""(function(){with({}){eval("for(arguments of [6]);")} log(arguments)})(2)""", "6")]
    [InlineData("""(function(){with({}){eval("for(arguments in {k:1});")} log(arguments)})(2)""", "k")]
    [InlineData("""(function(){with({}){eval("arguments??=1;arguments&&=2")} log(arguments)})(2)""", "2")]
    [InlineData("""(function(){with({}){eval("try{throw 1}catch(arguments){log(arguments)}")} log(typeof arguments)})(2)""", "1|object")]
    [InlineData("""(function(){with({}){eval("(function(){arguments=1})()")} log(typeof arguments)})(2)""", "object")]
    [InlineData("""(function(){with({}){eval("function arguments(){}")} log(typeof arguments)})(2)""", "function")]
    [InlineData("""(function(){with({}){eval("((arguments)=>log(arguments))(5)")} log(typeof arguments)})(2)""", "5|object")]
    [InlineData("""(function(){with({}){eval("{let x=1,y=arguments;log(y[0])}")}})(2)""", "2")]
    [InlineData("""(function(){with({}){eval("[(arguments)]=[6]")} log(arguments)})(2)""", "6")]
    [InlineData("""(function(){with({}){eval("(({a=(arguments=6)})=>a)({})")} log(arguments)})(2)""", "6")]
    [InlineData("""(function(){with({}){eval("eval('arguments=6')")} log(arguments)})(2)""", "6")]
    [InlineData("""(function(){with({}){log(eval("eval('arguments[0]')"))}})(2)""", "2")]
    [InlineData("""(function(){with({}){eval("var f=()=>{arguments=6};f()")} log(arguments)})(2)""", "6")]
    public void The_Callers_Arguments(string source, string expected) => Assert.Equal(expected, Run(source));

    // A body of literals, an empty one and one constant nested eval, which are answered from the parse.
    [Theory]
    [InlineData("""log(eval("1;2"))""", "2")]
    [InlineData("""log(eval("'use strict';3"))""", "3")]
    [InlineData("""log(eval(""),eval(";"),eval("/*c*/"),eval("{}"),eval(";;"),eval("{;}"))""", "undefined undefined undefined undefined undefined undefined")]
    [InlineData("""log(eval(";1"),eval("1;;"),eval("1;{}"))""", "1 1 1")]
    [InlineData("""log(eval("`a`"),eval("`a${1}b`"))""", "a a1b")]
    [InlineData("""log((function(){return eval("new.target")})()===undefined)""", "true")]
    [InlineData("""log(new (function F(){this.r=eval("new.target")===F}).r)""", "E TypeError")]
    [InlineData("""log((function(){var x=4;return eval("eval('x')")})())""", "4")]
    [InlineData("""log((function(eval){return eval("1")})(()=>8))""", "8")]
    [InlineData("""log((function(){return eval("eval(`x`+1)")}).call(1))""", "E ReferenceError")]
    [InlineData("""var x=3; log(eval("eval(`x`)"),eval("eval(`${1}2`)"))""", "3 12")]
    [InlineData("""log((function(){"use strict";return eval("eval('var z=1;typeof z')")})(), typeof z)""", "number undefined")]
    [InlineData("""log(eval("eval('eval(\"1+1\")')"))""", "2")]
    [InlineData("""with({eval:()=>9}){log(eval("1"))}""", "9")]
    [InlineData("""log(eval("({})"))""", "[object Object]")]
    [InlineData("""log(eval("{1}"),eval("{1;{2}}"))""", "1 2")]
    [InlineData("""function F(){this.r=eval("new.target")===F} log(new F().r)""", "true")]
    [InlineData("""log(eval("eval(`'${1.50}'`)"),eval("eval(`'${null}${true}'`)"))""", "1.5 nulltrue")]
    [InlineData("""(function(){"use strict";try{eval("010")}catch(e){log(e.name)}})()""", "SyntaxError")]
    [InlineData("""(function(){"use strict";try{eval("eval('010')")}catch(e){log(e.name)}})()""", "SyntaxError")]
    public void Code_That_Is_Not_Compiled(string source, string expected) => Assert.Equal(expected, Run(source));

    // What makes a call a direct eval, and what it hands to the code.
    [Theory]
    [InlineData("""var o={eval}; log((function(){var x=1;try{return o.eval("x")}catch(e){return e.name}})())""", "ReferenceError")]
    [InlineData("""log((function(){var x=1;return (eval)("x")})())""", "1")]
    [InlineData("""log((function(){var x=1;try{return eval?.("typeof x")}catch(e){return e.name}})())""", "undefined")]
    [InlineData("""log((function(){var x=1;return eval("x","y")})())""", "1")]
    [InlineData("""log((function(){var x=1;return e\u0076al("x")})())""", "1")]
    [InlineData("""var eval1=eval; log((function(){var x=1,eval=eval1;return eval("x")})())""", "1")]
    [InlineData("""log((function(eval){var x=1;return eval("x")})(eval))""", "1")]
    [InlineData("""log((function*(){let x=1;yield eval("x")})().next().value)""", "1")]
    [InlineData("""log((function(){return typeof eval("()=>1")})())""", "function")]
    [InlineData("""class A{constructor(){this.z=1}} class B extends A{constructor(){eval("super()")}} log(new B().z)""", "1")]
    [InlineData("""class A{constructor(){try{eval("super()")}catch(e){log(e.name)}}} new A""", "SyntaxError")]
    [InlineData("""class A{#p=6;m(){return eval("this.#p")}} log(new A().m())""", "6")]
    [InlineData("""class A{static x=eval("this.name")} log(A.x)""", "A")]
    [InlineData("""class A{[eval("'k'")](){return 1}} log(new A().k())""", "1")]
    public void The_Call(string source, string expected) => Assert.Equal(expected, Run(source));

    // The names a script logs, in order.
    private static string Run(string source)
    {
        using var context = new JSContext();
        context.Eval("var lines = [], log = (...values) => lines.push(values.map(String).join(' '));");
        context.Eval(source);
        return context.Eval("lines.join('|')").ToString();
    }
}
