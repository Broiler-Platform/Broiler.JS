// SJL-15.5 B-1 redo, commit 3d snippet 3d-21-hoisting-order-in-body [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// functions are initialised before the body runs, a nested block function at block entry
function f() { var r = [typeof a, typeof b]; function a() {} { r.push(typeof c); function c() {} } var b = 1; return r.join(""); }
print("3d-21-hoisting-order-in-body => " + f());
