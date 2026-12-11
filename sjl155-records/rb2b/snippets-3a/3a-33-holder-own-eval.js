// SJL-15.5 B-1 redo, commit 3a snippet 3a-33-holder-own-eval [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// A holder that is also its own sloppy-eval boundary: one arguments binding (the eval shadow is the created cell).
function f() { var g = () => { var b = typeof arguments; eval(""); { function arguments() {} } return b + "|" + typeof arguments; }; return g(); }
print("3a-33-holder-own-eval => " + f());
