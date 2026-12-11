// SJL-15.5 B-1 redo, commit 3a snippet 3a-19-function-eval-var [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control (V012's shape): a function's direct eval declares its var in the function.
var x = "outer"; function f() { eval('var x = "inner"'); return x; }
print("3a-19-function-eval-var => " + f() + "|" + x);
