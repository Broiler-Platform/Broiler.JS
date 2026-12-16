// SJL-15.5 B-1 redo, commit 3d snippet 3d-24-eval-declares-arguments [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// an eval program declaring arguments in a sloppy function (EvalArgumentsWriteScan's list test)
function f() { eval("var arguments = 1"); return arguments; }
function g() { eval("function arguments() { return 2; }"); return typeof arguments; }
print("3d-24-eval-declares-arguments => " + f() + "," + g());
