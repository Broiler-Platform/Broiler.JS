// SJL-15.5 B-1 redo, commit 3c snippet 3c-08-function-var-noinit-seeded [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// V010's family: the body's var of a parameter's name is a binding of its own, initialised from the parameter
function f(a, g = function () { return a; }) { var a; var r = a; a = 2; return r + "," + a + "," + g(); }
print("3c-08-function-var-noinit-seeded => " + f(1));
