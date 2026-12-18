function f1(){ var x = 'fi'; class C { y = eval('x'); } return new C().y; }
function f2(a){ class C extends (arguments[0] = 9, Object) {} return a; }
function f3(a){ return (() => { 'use strict'; return arguments[0]; })() + arguments.length; }
function g(a){ var h = () => { var r = typeof arguments; var arguments; { function arguments() {} } return r; }; return h(); }
function g2(){ var h = (a = 1) => { var arguments; { function arguments(){} } return typeof arguments; }; return h(); }
function k(){ function arguments(){ return 1; } return eval('typeof arguments'); }
var arguments = 1; var q = () => eval('arguments');
function nope(){ return eval?.('1') + (() => eval('2'))(); }
