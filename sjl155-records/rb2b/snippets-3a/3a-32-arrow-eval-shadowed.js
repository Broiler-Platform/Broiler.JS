// SJL-15.5 B-1 redo, commit 3a snippet 3a-32-arrow-eval-shadowed [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control: the same arrow naming x in its own code (the existing eval-shadow lowering already places the var).
var x = "g"; function f() { var x = 1; var g = () => { eval("var x = 2"); return x; }; return g() + ":" + x; }
print("3a-32-arrow-eval-shadowed => " + f());
