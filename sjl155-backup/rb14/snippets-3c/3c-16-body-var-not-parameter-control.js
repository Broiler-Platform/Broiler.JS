// SJL-15.5 B-1 redo, commit 3c snippet 3c-16-body-var-not-parameter-control [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// control (V009's shape): a body var that names no parameter is already the body's
var x = "outer";
function f(a = () => x) { var x = "inner"; return a() + "," + x; }
print("3c-16-body-var-not-parameter-control => " + f());
