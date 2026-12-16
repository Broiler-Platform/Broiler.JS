// SJL-15.5 B-1 redo, commit 3d snippet 3d-11-switch-scope [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// one scope for the whole case block; a case function is var-like for Annex B in sloppy code
var r = [];
switch (2) { case 1: let a = 1; case 2: function sf() { return typeof a; } r.push(typeof sf); }
var after = typeof sf;
try { r.push(sf()); } catch (e) { r.push(e.name); }
print("3d-11-switch-scope => " + r.join(",") + "," + after);
