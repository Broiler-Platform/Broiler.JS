// SJL-15.5 B-1 redo, commit 3a snippet 3a-39-arrow-var-arguments [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control (no holder): an arrow's own var arguments is the block function's alias (kind Var, not BlockFunctionAlias).
function f() { return (() => { var r = typeof arguments; var arguments; { function arguments() {} } return r + "|" + typeof arguments; })(); }
print("3a-39-arrow-var-arguments => " + f(1));
