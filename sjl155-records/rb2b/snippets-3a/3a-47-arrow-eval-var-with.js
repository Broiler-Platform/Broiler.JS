// SJL-15.5 B-1 redo, commit 3a snippet 3a-47-arrow-eval-var-with [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// An arrow's eval var read under a with (resolved at run time); the enclosing var is untouched.
function f() { var x = 0; return (() => { eval("var x = 1"); with ({}) { return x; } })() + "|" + x; }
print("3a-47-arrow-eval-var-with => " + f());
