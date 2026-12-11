// SJL-15.5 B-1 redo, commit 3a snippet 3a-05-y04-outer-reads [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// diag-01/12's description ("outer arrow also reads typeof arguments itself"), the read before its block.
function f() { return (() => { var own = typeof arguments; var h = () => { var g = () => eval("typeof arguments"); var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return own + "|" + h(); })(); }
print("3a-05-y04-outer-reads => " + f());
