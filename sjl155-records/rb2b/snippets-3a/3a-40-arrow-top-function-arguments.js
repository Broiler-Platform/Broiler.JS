// SJL-15.5 B-1 redo, commit 3a snippet 3a-40-arrow-top-function-arguments [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control (no holder): an arrow's top-level function arguments is the block function's alias (kind Function).
function f() { return (() => { var r = typeof arguments; { function arguments() {} } return r + "|" + typeof arguments; function arguments() { return 1; } })(); }
print("3a-40-arrow-top-function-arguments => " + f(1));
