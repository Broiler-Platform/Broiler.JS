// SJL-15.5 B-1 redo, commit 3b snippet 3b-04-eval-arguments-under-with [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Control (RB-2c review): eval code's Inherited arguments under a with the function's own body opens (not captured)
// reads the with object's arguments at the base already (VisitIdentifier -> ResolveIdentifier, with objects first)
// and at 3b through the inherited-arguments plan: unmoved. The captured-with shape is 3b-14.
function f() { with ({ arguments: 1 }) { return typeof eval('arguments'); } }
print("3b-04-eval-arguments-under-with => " + (f()));
