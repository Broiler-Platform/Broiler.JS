// SJL-15.5 B-1 redo, commit 3a snippet 3a-11-arrow-write-before [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Before the block runs, an assignment in the arrow reaches the enclosing function's binding.
function f() { var g = () => { arguments = 5; { function arguments() {} } return typeof arguments; }; var r = g(); return r + "|" + typeof arguments; }
print("3a-11-arrow-write-before => " + f());
