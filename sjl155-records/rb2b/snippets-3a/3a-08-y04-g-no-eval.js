// SJL-15.5 B-1 redo, commit 3a snippet 3a-08-y04-g-no-eval [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// diag-04/15's description ("g reads without eval").
function f() { return (() => { var h = () => { var g = () => typeof arguments; var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); }
print("3a-08-y04-g-no-eval => " + f());
