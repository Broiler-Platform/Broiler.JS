// SJL-15.5 B-1 redo, commit 3a snippet 3a-12-nonsimple-param-closure [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// A function with parameter expressions: the block function creates arguments in the separate VariableEnvironment;
// a parameter closure keeps the parameters' environment's arguments object.
function f(a = () => typeof arguments) { { function arguments() {} } return a() + "|" + typeof arguments; }
print("3a-12-nonsimple-param-closure => " + f());
