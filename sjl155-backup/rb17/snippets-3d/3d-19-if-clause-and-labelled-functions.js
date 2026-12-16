// SJL-15.5 B-1 redo, commit 3d snippet 3d-19-if-clause-and-labelled-functions [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a function as a whole if clause (implicit block) and a labelled function, sloppy
var r = [];
if (true) function ic() { return 1; }
r.push(ic());
if (false) ; else function ie() { return 2; }
r.push(ie());
lbl: function lf() { return 3; }
r.push(lf());
print("3d-19-if-clause-and-labelled-functions => " + r.join(","));
