function a(x) { arguments[0] = 1; return x; }
function b(x = 1) { return arguments.length; }
function c() { 'use strict'; return arguments; }
function d() { return () => arguments; }
var e = () => arguments;
arguments;
function f(arguments) { return arguments; }
function g(p = arguments) { return p; }
function h() { { function arguments() {} } }
var i = (a) => { { function a() {} } };
var j = (a, b = 1) => { { function arguments() {} } };
{ function arguments() {} }
function k() { eval('var arguments'); (eval)('1'); (0, eval)('2'); }
function l(p = eval('1')) { eval('2'); }
{ { function m() {} } let m; }
if (1) function n() {}
switch (1) { case 1: function o() {} }
var q = () => { delete arguments; };
