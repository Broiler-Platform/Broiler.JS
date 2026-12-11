// SJL-15.5 B-1 redo, commit 3a snippet 3a-14-function-copy-out [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control (Static: the model's alias is the Arguments binding, answer 53b): a simple function's copy-out.
function f() { var before = typeof arguments; { function arguments() {} } return before + "|" + typeof arguments + "|" + eval("typeof arguments"); }
print("3a-14-function-copy-out => " + f());
