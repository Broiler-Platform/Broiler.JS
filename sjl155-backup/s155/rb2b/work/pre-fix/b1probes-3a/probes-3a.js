// SJL-15.5 B-1 redo: B-1 probes proposed by commit 3a's design (RB-2b, 2026-12-11, paper), to be added to
// s155/b1probes/ before the set is hashed, before RB-4. Written from the merged words of rows RS2, FF5 and K14's entry
// (answer 95a): no window-1 name or text. Expected answers: node v22's (expected-3a.tsv); each expected not to move.
tt("rs2-arrow-block-arguments-enclosing", "__reached = true; function f() { var g = () => { { function arguments() {} } return typeof arguments; }; var r = g(); return r + '|' + typeof arguments; } f(1)");
tt("rs2-arrow-block-arguments-program", "__reached = true; var r = (() => { { function arguments() {} } return typeof arguments; })(); r + '|' + typeof globalThis.arguments");
tt("rs2-function-block-arguments-eval", "__reached = true; function f() { { function arguments() {} } return typeof arguments + '|' + eval('typeof arguments'); } f()");
tt("rs2-strict-arrow-eval-var", "__reached = true; function f() { 'use strict'; var g = () => { eval('var z = 1'); return typeof z; }; return g(); } f()");
tt("rs2-arrow-param-eval-arguments", "__reached = true; var f = (p = eval(\"var arguments = 'param'\"), q = () => arguments) => arguments; f() + '|' + typeof globalThis.arguments");
tt("rs2-with-direct-eval", "__reached = true; var o = { x: 'o' }; function f() { var x = 'f'; with (o) { return eval('x'); } } f()");
tt("rs2-arrow-eval-shadowed-var", "__reached = true; function f() { var x = 1; var g = () => { eval('var x = 2'); return x; }; return g() + ':' + x; } f()");
tt("rs2-arrow-eval-closure", "__reached = true; function f() { var g = () => { eval('var y = 3'); return () => y; }; var k = g(); return k() + ':' + typeof y; } f()");
tt("rs2-for-let-direct-eval", "__reached = true; var r = []; for (let i = 0; i < 3; i++) { r.push(() => eval('i')); } r.map(function (g) { return g(); }).join()");
