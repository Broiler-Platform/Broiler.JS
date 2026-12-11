// SJL-15.5 B-1 redo, commit 3a snippet 3a-16-arrow-eval-var-local [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// FF5: a direct eval in an arrow declares its var in the arrow's own VariableEnvironment (V015's shape:
// the arrow names x only inside eval code, so no eval shadow is made for it).
var x = "g"; function f() { var x = 1; var g = () => { eval("var x = 2"); return eval("x"); }; return g() + ":" + x; }
print("3a-16-arrow-eval-var-local => " + f());
