// SJL-15.5 B-1 redo, commit 3a snippet 3a-09-arrow-keeps-enclosing [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// An arrow's block function arguments creates the binding in the arrow's own VariableEnvironment (B.3.2.1).
function f() { var g = () => { { function arguments() {} } return typeof arguments; }; var r = g(); return r + "|" + typeof arguments; }
print("3a-09-arrow-keeps-enclosing => " + f(1));
