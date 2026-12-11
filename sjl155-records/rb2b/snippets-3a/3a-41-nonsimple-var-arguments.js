// SJL-15.5 B-1 redo, commit 3a snippet 3a-41-nonsimple-var-arguments [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control (no holder): a function with parameter expressions and a body var arguments (alias kind Var).
function f(a = 0) { var r = typeof arguments; var arguments; { function arguments() {} } return r + "|" + typeof arguments; }
print("3a-41-nonsimple-var-arguments => " + f(1));
