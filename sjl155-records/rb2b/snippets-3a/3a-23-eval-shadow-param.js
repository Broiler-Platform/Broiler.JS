// SJL-15.5 B-1 redo, commit 3a snippet 3a-23-eval-shadow-param [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control: a parameter eval's var (the existing eval-shadow lowering).
var y = "outer"; function f(p = eval("var y = 'param'"), q = () => y) { return q() + "|" + y; }
print("3a-23-eval-shadow-param => " + f() + "|" + y);
