// SJL-15.5 B-1 redo, commit 3a snippet 3a-50-eval-code-holder [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// A holder arrow at the top level of a direct eval's code: its outer is the caller's binding, which 3a cannot name.
function f() { return eval("(() => { var r = typeof arguments; { function arguments() {} } return r + '|' + typeof arguments; })()"); }
print("3a-50-eval-code-holder => " + f(1));
