// SJL-15.5 B-1 redo, commit 3c snippet 3c-15-strict-outer-v010 [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// strictness does not change a function's separation (HasParameterExpressions alone)
function outer() { "use strict"; function f(a, b = function () { return a; }) { var a = 2; return a + "," + b(); } return f(1); }
print("3c-15-strict-outer-v010 => " + outer());
