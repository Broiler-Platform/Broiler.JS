// SJL-15.5 B-1 redo, commit 3a snippet 3a-51-eval-arrow-in-holder [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// An eval boundary inside a holder: the inner arrow's arguments reaches the holder's binding through its own.
function f() { var h = () => { var g = () => { eval(""); return typeof arguments; }; var b = g(); { function arguments() {} } return b + "|" + g(); }; return h(); }
print("3a-51-eval-arrow-in-holder => " + f(1));
