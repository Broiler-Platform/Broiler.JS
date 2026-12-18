// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// R-3c-8(a): a top-level function declaration of a parameter name initialises the parameter binding itself
function f(a) { var before = typeof a; function a() {} return before + "," + typeof a; }
function g([a]) { function a() {} return typeof a; }
print("td-03-function-decl-param-single-env => " + f(1) + "," + g([1]));
