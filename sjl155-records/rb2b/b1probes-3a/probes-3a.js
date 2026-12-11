// SJL-15.5 B-1 redo: B-1 probes proposed by commit 3a's design (RB-2b, 2026-12-11, paper), to be added to
// s155/b1probes/ before the set is hashed, before RB-4 (four, after the fixer held five: held-3a/). Written from the merged words of rows RS2, FF5 and K14's entry
// (answer 95a): no window-1 name or text. Expected answers: node v22's (expected-3a.tsv); each expected not to move.
tt("rs2-function-block-arguments-eval", "__reached = true; function f() { { function arguments() {} } return typeof arguments + '|' + eval('typeof arguments'); } f()");
tt("rs2-strict-arrow-eval-var", "__reached = true; function f() { 'use strict'; var g = () => { eval('var z = 1'); return typeof z; }; return g(); } f()");
tt("rs2-arrow-param-eval-arguments", "__reached = true; var f = (p = eval(\"var arguments = 'param'\"), q = () => arguments) => arguments; f() + '|' + typeof globalThis.arguments");
tt("rs2-with-direct-eval", "__reached = true; var o = { x: 'o' }; function f() { var x = 'f'; with (o) { return eval('x'); } } f()");
