// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// DE1: a body let shadows nothing outside; a closure created before a let reads it after initialisation
function f() { var g = () => v; let v = 5; return g(); }
function h(p) { { let p = 2; } return p; }
print("td-22-function-lexical-collisions => " + f() + "," + h(1));
