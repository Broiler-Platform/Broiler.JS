// SJL-15.5 B-1 redo, commit 3b snippet 3b-14-arrow-eval-arguments-captured-with [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// M3/M7 (role of the lost d2-18, recorded object -> number, inferred): an arrow made under a with reads arguments in its
// direct eval; the with is captured, which the base's run-time lookup skips for the overlay's arguments binding.
function f() { with ({ arguments: 1 }) { return (() => typeof eval('arguments'))(); } }
print("3b-14-arrow-eval-arguments-captured-with => " + (f()));
