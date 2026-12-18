// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// DE1/SC: a block lexical shadows the outer one; closures keep their own scope
let x = "o"; var f;
{ let x = "i"; f = function () { return x; }; }
var g; { const x = "c"; { let x = "n"; g = () => x; } }
print("td-10-block-shadowing-closures => " + x + "," + f() + "," + g());
