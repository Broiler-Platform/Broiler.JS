// SJL-15.5 B-1 redo, commit 3a snippet 3a-44-holder-param-eval [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// A holder arrow whose parameter initialiser's eval declares arguments (the calleeEnv binding, FDI step 19).
function f() { return ((a = eval("var arguments = 1")) => { var r = typeof arguments; { function arguments() {} } return r + "|" + typeof arguments; })(); }
print("3a-44-holder-param-eval => " + f(9));
