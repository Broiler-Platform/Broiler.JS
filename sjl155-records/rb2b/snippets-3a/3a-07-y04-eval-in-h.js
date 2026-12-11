// SJL-15.5 B-1 redo, commit 3a snippet 3a-07-y04-eval-in-h [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// diag-03/14's description ("eval in h").
function f() { return (() => { var h = () => { var b = eval("typeof arguments"); { function arguments() {} } return b + ":" + eval("typeof arguments"); }; { function arguments() {} } return h(); })(); }
print("3a-07-y04-eval-in-h => " + f());
