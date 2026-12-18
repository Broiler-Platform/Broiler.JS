// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// DE1: let/const/class in a block or case block are uninitialised until their declaration (TDZ)
var out = [];
{ try { x; } catch (e) { out.push(e.name); } let x = 1; out.push(x); }
switch (1) { case 0: let y = 1; case 1: try { y; } catch (e) { out.push(e.name); } }
{ try { new K(); } catch (e) { out.push(e.name); } class K {} }
{ let read = function () { return z; }; try { read(); } catch (e) { out.push(e.name); } const z = 7; out.push(read()); }
print("td-09-tdz-block-switch-class => " + out.join(","));
