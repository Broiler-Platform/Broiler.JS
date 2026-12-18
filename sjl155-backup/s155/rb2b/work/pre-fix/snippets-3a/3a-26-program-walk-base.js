// SJL-15.5 B-1 redo, commit 3a snippet 3a-26-program-walk-base [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Control for the same walk at the base: a function's eval-declared var and an indirect eval it then calls.
function f() { eval("var q = 1"); return (0, eval)("typeof q"); }
print("3a-26-program-walk-base => " + f());
