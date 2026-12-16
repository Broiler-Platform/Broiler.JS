// SJL-15.5 B-1 redo, commit 3d snippet 3d-18-eval-var-into-function [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a direct eval's var lands in the calling function's var scope; a strict eval's var stays in the eval
function f() { { let z = 2; eval("var w = z"); } return w; }
function g() { eval("function ef() { return 3; }"); return ef(); }
function h() { "use strict"; eval("var sv = 1"); return typeof sv; }
print("3d-18-eval-var-into-function => " + f() + "," + g() + "," + h());
