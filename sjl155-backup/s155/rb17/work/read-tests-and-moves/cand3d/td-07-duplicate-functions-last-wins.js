// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// DE2 dedup: the last function declaration of a name initialises it; a var initialiser runs later
var t1 = typeof td07f;
function td07f() { return 1; }
function td07f() { return 2; }
var td07v = td07g; var td07g = 0; function td07g() {}
function inner() { var s = typeof q; function q() { return "a"; } var q; function q() { return "b"; } return s + ":" + q(); }
print("td-07-duplicate-functions-last-wins => " + t1 + "," + td07f() + "," + typeof td07v + "," + typeof td07g + "," + inner());
