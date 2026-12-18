// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// R-3c-8(a): the body var is the mapped parameter binding (sloppy, simple list)
function f(a) { var a; arguments[0] = 9; return a; }
function g(a) { var a = 3; return arguments[0]; }
print("td-04-mapped-arguments-var-param => " + f(1) + "," + g(1));
