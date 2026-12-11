// SJL-15.5 B-1 redo, commit 3a snippet 3a-38-param-named-arguments [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control: an arrow parameter named arguments; its block function has no alias (B.3.2.1), so the arrow is no holder.
function f() { var g = (arguments) => { { function arguments() {} } return eval("typeof arguments"); }; return g(5); }
print("3a-38-param-named-arguments => " + f());
