// SJL-15.5 B-1 redo, commit 3a snippet 3a-42-holder-under-arrow-eval [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// A holder inside an arrow whose own eval declares arguments: before its block the holder reads that binding.
function f() { return (() => { eval("var arguments = 1"); return (() => { var r = typeof arguments; { function arguments() {} } return r + "|" + typeof arguments; })(); })(); }
print("3a-42-holder-under-arrow-eval => " + f(9));
