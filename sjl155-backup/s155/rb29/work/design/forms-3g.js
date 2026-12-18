// RB-29 (design-3g 3.6): node answers for the forms where the model's free names, captures, self-name fact or
// direct-eval-or-with fact differ from FreeNameScan's at o3f. 3g changes only the two off-by-default instruments'
// counts at these forms, never a program's answer; the value printed is what every build must keep (o3f = 3g).
// Each source is a Script run by vm.runInNewContext in a fresh context; one line "<id>\t<value>".
'use strict';
const vm = require('vm');
const forms = [
  // I1: a named function expression's own name used only by a nested arrow (FunctionNameReferenced true; FNS false).
  ['I1-self-name-nested', 'var f = function g(){ return () => g; }; typeof f()();'],
  // I2: defaults and computed keys inside a var pattern (FNS walks no var pattern; the model counts x, y, k).
  ['I2-var-pattern-defaults', 'function outer(){ var x = 1, y = 2, k = "p"; var inner = function(o){ var {a = x} = o; var [b = y] = []; var {[k]: v} = o; return a + b + String(v); }; return inner({p: 3}); } outer();'],
  // I3: a reference in a nested function before a let of the same function (FNS free; the model bound).
  ['I3-lexical-before-let', 'var x = 0; function P(){ var h = function(){ return x; }; let x = 1; return h(); } P();'],
  // I4: a class declaration's name read by a nested arrow (FNS binds no class name).
  ['I4-class-name', 'var C = 0; function P(){ class C {} return () => typeof C; } P()();'],
  // I5: a parameter default naming a later parameter, and arguments in a default (FNS: free; the model: bound).
  ['I5-param-order', 'var b = 0; function f(a = b, b){ return a; } var r; try { r = f(); } catch (e) { r = e.name; } r;'],
  ['I5-arguments-default', 'function o(){ return function f(a = arguments){ return typeof a; }; } o()();'],
  // I6: a strict block function (FNS binds g at function scope; the model: g free, Global).
  ['I6-strict-block-function', '"use strict"; function f(){ { function g(){} } return typeof g; } f();'],
  // I7: a let in a switch case read by a nested arrow (FNS binds y in f; the model: free, Global).
  ['I7-switch-let', 'function f(){ switch (0) { case 0: let y = 1; } return () => typeof y; } f()();'],
  // I8: an optional call of eval (not a direct eval: the model's DirectEvalOrWithWithin false; FNS Dynamic if the
  // bridge keeps the identifier callee).
  ['I8-optional-eval', 'var q = "outer"; function f(){ var q = "inner"; return eval?.("q"); } f();'],
  // I9: debugger (Dynamic in neither; FNS's comment says otherwise).
  ['I9-debugger', 'function f(){ debugger; return 1; } f();'],
  // I10: a direct eval inside a nested function (Dynamic in both: transitive).
  ['I10-nested-eval', 'function outer(){ var q = 1; return (function(){ return eval("q"); })(); } outer();'],
];
console.log('# node ' + process.version);
for (const [id, source] of forms) {
  let value;
  try {
    value = vm.runInNewContext(source, {});
    value = typeof value === 'string' ? JSON.stringify(value) : String(value);
  } catch (e) {
    value = 'THROWS ' + e.name;
  }
  console.log(id + '\t' + value);
}
