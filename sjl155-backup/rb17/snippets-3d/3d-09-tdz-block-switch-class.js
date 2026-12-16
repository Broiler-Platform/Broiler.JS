// SJL-15.5 B-1 redo, commit 3d snippet 3d-09-tdz-block-switch-class [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// let, const and class in a block or case block are uninitialised until their declaration
var out = [];
{ try { x; } catch (e) { out.push(e.name); } let x = 1; out.push(x); }
switch (1) { case 0: let y = 1; case 1: try { y; } catch (e) { out.push(e.name); } }
{ try { new K(); } catch (e) { out.push(e.name); } class K {} }
{ let read = function () { return z; }; try { read(); } catch (e) { out.push(e.name); } const z = 7; out.push(read()); }
print("3d-09-tdz-block-switch-class => " + out.join(","));
