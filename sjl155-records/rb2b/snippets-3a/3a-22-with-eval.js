// SJL-15.5 B-1 redo, commit 3a snippet 3a-22-with-eval [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control (V018's shape through an eval): with stays the run-time lookup at 3a.
var o = { x: "o" }; function f() { var x = "f"; with (o) { return eval("x"); } }
print("3a-22-with-eval => " + f());
