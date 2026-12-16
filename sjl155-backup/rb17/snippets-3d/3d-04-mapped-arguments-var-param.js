// SJL-15.5 B-1 redo, commit 3d snippet 3d-04-mapped-arguments-var-param [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// the body var is the mapped parameter binding (sloppy, simple list); no gated input covers it
function f(a) { var a; arguments[0] = 9; return a; }
function g(a) { var a = 3; return arguments[0]; }
print("3d-04-mapped-arguments-var-param => " + f(1) + "," + g(1));
