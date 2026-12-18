// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// W1c: a var in a class static block is the block own (not the program global)
var outer = "o";
class S { static { var outer = "i"; var td16 = 1; } }
print("td-16-static-block-var => " + outer + "," + ("td16" in globalThis) + "," + typeof td16);
