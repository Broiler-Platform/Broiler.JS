// SJL-15.5 B-1 redo: B-1 probes proposed by commit 3b's design (RB-2c, 2026-12-11, paper), to be added to
// s155/b1probes/ before the set is hashed, before RB-4. Written from the merged words of rows RS1, RS2 and RS3 and
// the merged test Issue921EvalWithOrderingTests (answer 95a): no window-1 name or text. Expected answers: node v22's
// (expected-3b.tsv); each expected not to move at any commit (99a).
tt("rs1-function-ctor-params-static", "__reached = true; var h = new Function('a', 'undefined', 'return a + \":\" + typeof undefined;'); h(1, 2)");
tt("rs2-with-closure-reads-with-object", "__reached = true; function m(x) { with ({ x: 9000 }) return function (y) { return x + y; }; } m(3)(10)");
tt("rs1-eval-own-var-nested-reader", "__reached = true; var e = 'outer'; function g() { var e = 'e'; eval(''); return (function () { return e; })(); } g()");
