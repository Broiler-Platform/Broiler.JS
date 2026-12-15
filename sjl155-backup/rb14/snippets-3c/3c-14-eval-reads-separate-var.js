// SJL-15.5 B-1 redo, commit 3c snippet 3c-14-eval-reads-separate-var [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// a body direct eval reads the body's binding, not the parameter
function f(a, g = () => a) { var a = 2; return eval("a") + "," + g(); }
print("3c-14-eval-reads-separate-var => " + f(1));
