// SJL-15.5 B-1 redo, commit 3d snippet 3d-22-function-lexical-collisions [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a closure made before a body let reads it after its initialisation; a block let does not touch the parameter
function f() { var g = () => v; let v = 5; return g(); }
function h(p) { { let p = 2; } return p; }
print("3d-22-function-lexical-collisions => " + f() + "," + h(1));
