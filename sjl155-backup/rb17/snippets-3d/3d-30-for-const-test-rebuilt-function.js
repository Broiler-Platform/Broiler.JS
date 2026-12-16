// SJL-15.5 B-1 redo, commit 3d snippet 3d-30-for-const-test-rebuilt-function [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a function in a const C-style head's test that names the head binding: AstReduce rebuilds its body without a list (ForLoopPreparation L933)
var seen = [];
for (const i = 0; (function () { seen.push(typeof t); var t = 1; { let u = 2; seen.push(u); } return i < 0; })(); ) {}
print("3d-30-for-const-test-rebuilt-function => " + seen.join(",") + "," + typeof t);
