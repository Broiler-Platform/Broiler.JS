// SJL-15.5 B-1 redo, commit 3a snippet 3a-49-function-param-expr-own-param [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control (a base answer 3a keeps): the same shape in a non-arrow function.
function f(a = 1, g = () => a) { eval("var a = 2"); return a + ":" + g(); }
print("3a-49-function-param-expr-own-param => " + f());
