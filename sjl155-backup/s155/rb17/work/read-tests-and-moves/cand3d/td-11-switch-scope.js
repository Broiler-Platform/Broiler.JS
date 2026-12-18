// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// DE1: one scope for the whole case block; a case function is Annex B hoisted in sloppy code
var r = [];
switch (2) { case 1: let a = 1; case 2: function sf() { return typeof a; } r.push(typeof sf); }
var after = typeof sf;
try { r.push(sf()); } catch (e) { r.push(e.name); }
print("td-11-switch-scope => " + r.join(",") + "," + after);
