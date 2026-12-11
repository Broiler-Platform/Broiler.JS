// SJL-15.5 B-1 redo, commit 3a snippet 3a-45-arrow-eval-arguments-with [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// An arrow's eval declares arguments; the arrow reads it under a with whose object lacks it.
function f() { return (() => { eval("var arguments = 1"); with ({}) { return typeof arguments; } })() + "|" + typeof arguments; }
print("3a-45-arrow-eval-arguments-with => " + f(9));
