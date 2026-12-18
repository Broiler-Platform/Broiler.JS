// node answers for the JS sources of DeferralPopulationTests and CaptureLayoutTests at o3f (each evaluated as a Script by
// vm.runInNewContext, the value of its last expression statement printed). The C# tests assert instrument counts, not
// these values, except CountingChangesNoAnswer, which compares the engine with itself.
'use strict';
const vm = require('vm');
const fixtures = [
  ['DP.ownBindings', 'function f(a, b) { var c = a + b; return c; } f(1, 2);'],
  ['DP.globals', 'function f(x) { return Math.abs(x); } f(-1);'],
  ['DP.enclosingLocal', 'function outer() { var q = 1; var inner = function () { return q; }; return inner(); } outer();'],
  ['DP.sameBody.free', 'var inner = function () { return q; }; typeof inner;'],
  ['DP.sameBody.captured', 'function outer() { var q = 1; var inner = function () { return q; }; return inner(); } outer();'],
  ['DP.paramShadow', 'function outer() { var q = 1; var inner = function (q) { return q; }; return inner(2); } outer();'],
  ['DP.innerVar', 'function outer() { var q = 1; var inner = function () { var r = q; var q = 2; return r; }; return inner(); } outer();'],
  ['DP.nfe', 'var f = function g(n) { return n < 1 ? 0 : g(n - 1); }; f(3);'],
  ['DP.transitive', 'function outer() { var q = 1; var middle = function () { var deep = function () { return q; }; return deep(); }; return middle(); } outer();'],
  ['DP.directEval', "function outer() { var q = 1; var inner = function (s) { return eval(s); }; return inner('q'); } outer();"],
  ['DP.with', 'var o = { q: 1 }; var inner = function () { with (o) { return q; } }; inner();'],
  ['DP.poison', "function outer() { var inner = function (s) { return eval(s); }; return inner('1'); } function beside() { return 1; } outer(); beside();"],
  ['DP.everySite', 'function a() { return 1; } var b = function () { return 2; }; var c = () => 3; var o = { m: function () { return 4; }, get g() { return 5; } }; a(); b(); c(); o.m(); o.g;'],
  ['DP.topLet', 'let q = 1; var inner = function () { return q; }; inner();'],
  ['DP.noCell', 'var f = function g() { var inner = function () { return typeof g; }; return inner(); }; f();'],
  ['DP.topVar', 'var q = 1; var inner = function () { return q; }; inner();'],
  ['DP.countingChangesNoAnswer', 'function outer() { var q = 1; var inner = function () { return q; }; var tierable = function (n) { var s = 0; for (var i = 0; i < n; i++) { s = s + i; } return s; }; return inner() + tierable(10); } outer();'],
  ['CL.threeLevels', 'function outer() { var q = 1; return (function () { return (function () { return (function () { return q; })(); })(); })(); } outer();'],
  ['CL.writeThrough', 'function outer() { var q = 1; var bump = function () { q = q + 1; }; bump(); bump(); return q; } outer();'],
  ['CL.perIteration', 'var fs = []; for (let i = 0; i < 3; i++) { fs.push(function () { return i; }); } fs[0]() + fs[1]() + fs[2]();'],
  ['CL.catch', 'function outer() { var q = 1; try { throw 2; } catch (e) { var inner = function () { return q + e; }; return inner(); } } outer();'],
  ['CL.selfDecl', 'function outer() { function fact(n) { return n < 2 ? 1 : n * fact(n - 1); } return fact(5); } outer();'],
  ['CL.nfeDecl', 'function g(n) { return n < 1 ? 0 : g(n - 1); } g(3);'],
  ['CL.synthetic', 'function Outer() { this.v = 1; var self = this; this.get = function () { return self.v + arguments.length; }; } var o = new Outer(); o.get();'],
];
console.log('# node ' + process.version);
for (const [name, source] of fixtures) {
  let value;
  try {
    value = vm.runInNewContext(source, {});
    value = typeof value === 'string' ? JSON.stringify(value) : String(value);
  } catch (e) {
    value = 'THROWS ' + e.name;
  }
  console.log(name + '\t' + value);
}
