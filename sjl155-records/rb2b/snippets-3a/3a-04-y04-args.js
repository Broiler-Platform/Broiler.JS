// SJL-15.5 B-1 redo, commit 3a snippet 3a-04-y04-args [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// diag-16's description ("f(7,8)"; c3a2 answered object2:function): the first read shows which binding it reached.
function f() { return (() => { var h = () => { var g = () => eval("typeof arguments === 'object' ? 'object' + arguments.length : typeof arguments"); var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); }
print("3a-04-y04-args => " + f(7, 8));
