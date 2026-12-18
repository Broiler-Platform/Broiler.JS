// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// FastCompiler L1010 (EvalArgumentsWriteScan): an eval program declaring arguments in a sloppy function
function f() { eval("var arguments = 1"); return arguments; }
function g() { eval("function arguments() { return 2; }"); return typeof arguments; }
print("td-24-eval-declares-arguments => " + f() + "," + g());
