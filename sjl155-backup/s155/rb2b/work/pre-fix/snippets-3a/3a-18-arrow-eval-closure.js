// SJL-15.5 B-1 redo, commit 3a snippet 3a-18-arrow-eval-closure [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// An arrow's eval-declared var read by a closure after the arrow returned; not visible outside the arrow.
function f() { var g = () => { eval("var y = 3"); return () => y; }; var k = g(); return k() + ":" + typeof y; }
print("3a-18-arrow-eval-closure => " + f());
