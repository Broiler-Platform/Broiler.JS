// SJL-15.5 B-1 redo, commit 3a snippet 3a-21-arrow-param-eval [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control (test262 eval-code/direct/arrow-fn-* shape): an arrow's parameter eval declares arguments.
const f = (p = eval("var arguments = 'param'"), q = () => arguments) => arguments;
print("3a-21-arrow-param-eval => " + f() + "|" + typeof arguments);
