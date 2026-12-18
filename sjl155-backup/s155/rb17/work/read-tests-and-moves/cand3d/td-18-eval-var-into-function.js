// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// SC2 eval scope: a direct eval var lands in the calling function var scope; a block let stays in the block
function f() { { let z = 2; eval("var w = z"); } return w; }
function g() { eval("function ef() { return 3; }"); return ef(); }
function h() { "use strict"; eval("var sv = 1"); return typeof sv; }
print("td-18-eval-var-into-function => " + f() + "," + g() + "," + h());
