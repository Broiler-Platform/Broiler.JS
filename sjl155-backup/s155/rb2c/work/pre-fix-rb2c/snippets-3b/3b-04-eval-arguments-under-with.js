// SJL-15.5 B-1 redo, commit 3b snippet 3b-04-eval-arguments-under-with [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Role of the lost d2-18 (recorded object -> number): eval code's Inherited arguments resolves through a with object
// that has an arguments property before the function's arguments object.
function f() { with ({ arguments: 1 }) { return typeof eval('arguments'); } }
print("3b-04-eval-arguments-under-with => " + (f()));
