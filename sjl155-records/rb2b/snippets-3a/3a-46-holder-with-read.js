// SJL-15.5 B-1 redo, commit 3a snippet 3a-46-holder-with-read [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// A holder arrow reads arguments under a with whose object lacks it, after its block.
function f() { var o = {}; return (() => { { function arguments() {} } with (o) { return typeof arguments; } })(); }
print("3a-46-holder-with-read => " + f(9));
