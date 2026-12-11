// SJL-15.5 B-1 redo, commit 3a snippet 3a-20-strict-arrow-eval [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control: strict eval code keeps its own variable environment.
function f() { "use strict"; var g = () => { eval("var z = 1"); return typeof z; }; return g(); }
print("3a-20-strict-arrow-eval => " + f());
