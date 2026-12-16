// SJL-15.5 B-1 redo, commit 3d snippet 3d-10-block-shadowing-closures [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a block lexical shadows the outer one; closures keep their own block scope
let x = "o"; var f;
{ let x = "i"; f = function () { return x; }; }
var g; { const x = "c"; { let x = "n"; g = () => x; } }
print("3d-10-block-shadowing-closures => " + x + "," + f() + "," + g());
