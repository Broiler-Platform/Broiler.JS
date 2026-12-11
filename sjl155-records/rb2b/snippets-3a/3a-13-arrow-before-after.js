// SJL-15.5 B-1 redo, commit 3a snippet 3a-13-arrow-before-after [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control: inside the arrow, before its block the enclosing arguments object, after it the function.
function f() { var g = (a) => { var before = typeof arguments; { function arguments() {} } return before + "|" + typeof arguments; }; return g(1); }
print("3a-13-arrow-before-after => " + f());
