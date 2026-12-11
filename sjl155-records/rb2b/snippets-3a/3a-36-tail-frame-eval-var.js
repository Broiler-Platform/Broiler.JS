// SJL-15.5 B-1 redo, commit 3a snippet 3a-36-tail-frame-eval-var [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// M5's rule-(b) clause: an arrow whose eval declared into its frame tail-calls an arrow whose eval reads the var.
function f() { var g = () => { eval("var x = 2"); var h = () => eval("x"); return h(); }; return g(); }
print("3a-36-tail-frame-eval-var => " + f());
