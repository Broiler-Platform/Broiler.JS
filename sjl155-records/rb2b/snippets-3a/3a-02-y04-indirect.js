// SJL-15.5 B-1 redo, commit 3a snippet 3a-02-y04-indirect [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// diag-11's description ("indirect eval of y04"): y04's text as global code of an indirect eval.
var src = "function f() { return (() => { var h = () => { var g = () => eval(\"typeof arguments\"); var b = g(); { function arguments() {} } return b + \":\" + g(); }; { function arguments() {} } return h(); })(); } f();";
print("3a-02-y04-indirect => " + (0, eval)(src));
