// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): 3b-17 / R-3b-13 kin: a Script block function the model refuses, then a global eval alias
{ { function q() { return 1; } } let q; }
var t1 = typeof q;
eval("{ function q() { return 2; } }");
print("c3e-15-global-eval-alias => " + t1 + ":" + typeof q + ":" + q());
