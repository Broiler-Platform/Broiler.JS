// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF3 (ArgumentsMapped). Mapped and unmapped objects: an arrow write, an eval write, a rest list, strict.
function f(a) { (() => { arguments[0] = 2; })(); return a; }
function g(a) { eval("arguments[0] = 3"); return a; }
function h(a, ...r) { arguments[0] = 4; return a; }
function k(a) { "use strict"; arguments[0] = 5; return a; }
print("3e-13-mapped-unmapped => " + f(1) + ":" + g(1) + ":" + h(1) + ":" + k(1));
