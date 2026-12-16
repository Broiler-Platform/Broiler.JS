// SJL-15.5 B-1 redo, commit 3d snippet 3d-27-if-clause-function-named-as-parameter [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// the bridge's synthetic if-clause block (a function whose name shadows a parameter): the block's list from the model's implicit Block scope
function f(g) { if (true) function g() { return 2; } return typeof g; }
function h(g) { var r = 0; if (true) function g() { return 3; } return r + "," + typeof g; }
print("3d-27-if-clause-function-named-as-parameter => " + f(1) + "," + h(1));
