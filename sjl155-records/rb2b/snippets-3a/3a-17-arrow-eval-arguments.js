// SJL-15.5 B-1 redo, commit 3a snippet 3a-17-arrow-eval-arguments [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// 74a: an arrow's arguments under its own sloppy direct eval (Dynamic/SloppyDirectEval).
function f() { var g = () => { eval("var arguments = 1"); return typeof arguments; }; return g() + ":" + typeof arguments; }
print("3a-17-arrow-eval-arguments => " + f(1));
