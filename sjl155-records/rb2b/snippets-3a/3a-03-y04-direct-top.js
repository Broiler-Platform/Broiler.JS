// SJL-15.5 B-1 redo, commit 3a snippet 3a-03-y04-direct-top [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// diag-18's description ("y04 as direct eval at a Script's top level").
var src = "function f() { return (() => { var h = () => { var g = () => eval(\"typeof arguments\"); var b = g(); { function arguments() {} } return b + \":\" + g(); }; { function arguments() {} } return h(); })(); } f();";
print("3a-03-y04-direct-top => " + eval(src));
