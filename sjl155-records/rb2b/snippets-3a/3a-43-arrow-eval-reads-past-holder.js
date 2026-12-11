// SJL-15.5 B-1 redo, commit 3a snippet 3a-43-arrow-eval-reads-past-holder [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// The same arrow reads arguments itself after a nested holder has run.
function f() { return (() => { eval("var arguments = 1"); var h = () => { var r = typeof arguments; { function arguments() {} } return r; }; return h() + "|" + typeof arguments; })(); }
print("3a-43-arrow-eval-reads-past-holder => " + f(9));
