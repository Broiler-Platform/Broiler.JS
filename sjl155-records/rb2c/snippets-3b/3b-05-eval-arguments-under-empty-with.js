// SJL-15.5 B-1 redo, commit 3b snippet 3b-05-eval-arguments-under-empty-with [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Control of 3b-04 (role of the lost 3b-08, recorded 'object'): the with object has no arguments property.
function f() { with ({}) { return typeof eval('arguments'); } }
print("3b-05-eval-arguments-under-empty-with => " + (f()));
