// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): FF3: mapped and unmapped objects, through an arrow and an eval
function f(a) { (() => { arguments[0] = 2; })(); return a; }
function g(a) { eval("arguments[0] = 3"); return a; }
function h(a, ...r) { arguments[0] = 4; return a; }
function k(a) { "use strict"; arguments[0] = 5; return a; }
print("c3e-13-mapped-unmapped => " + f(1) + ":" + g(1) + ":" + h(1) + ":" + k(1));
