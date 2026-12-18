// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// DE1/B.3.4: a function as a whole if clause (implicit block) and a labelled function, sloppy
var r = [];
if (true) function ic() { return 1; }
r.push(ic());
if (false) ; else function ie() { return 2; }
r.push(ie());
lbl: function lf() { return 3; }
r.push(lf());
print("td-19-if-clause-and-labelled-functions => " + r.join(","));
