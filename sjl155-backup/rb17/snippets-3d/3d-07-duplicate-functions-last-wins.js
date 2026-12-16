// SJL-15.5 B-1 redo, commit 3d snippet 3d-07-duplicate-functions-last-wins [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// duplicate var and function names: the last function declaration initialises; one binding per name
var t1 = typeof td07f;
function td07f() { return 1; }
function td07f() { return 2; }
var td07v = td07g; var td07g = 0; function td07g() {}
function inner() { var s = typeof q; function q() { return "a"; } var q; function q() { return "b"; } return s + ":" + q(); }
print("3d-07-duplicate-functions-last-wins => " + t1 + "," + td07f() + "," + typeof td07v + "," + typeof td07g + "," + inner());
