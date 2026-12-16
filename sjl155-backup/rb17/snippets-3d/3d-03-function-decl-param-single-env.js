// SJL-15.5 B-1 redo, commit 3d snippet 3d-03-function-decl-param-single-env [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a top-level function declaration of a parameter name initialises the parameter binding itself
function f(a) { var before = typeof a; function a() {} return before + "," + typeof a; }
function g([a]) { function a() {} return typeof a; }
print("3d-03-function-decl-param-single-env => " + f(1) + "," + g([1]));
