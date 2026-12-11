// SJL-15.5 B-1 redo, commit 3a snippet 3a-35-param-arrow-body-eval [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Rule (b) by the arrow's own position: an eval in the body of an arrow that stands in a parameter initialiser.
function f(p = () => { eval("var x = 1"); return x; }) { return p() + ":" + typeof x; }
print("3a-35-param-arrow-body-eval => " + f());
