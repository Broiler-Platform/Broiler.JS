// SJL-15.5 B-1 redo, commit 3a snippet 3a-06-y04-h-plain [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// diag-02/13's description ("h has no block function").
function f() { return (() => { var h = () => { var g = () => eval("typeof arguments"); var b = g(); return b + ":" + g(); }; { function arguments() {} } return h(); })(); }
print("3a-06-y04-h-plain => " + f());
