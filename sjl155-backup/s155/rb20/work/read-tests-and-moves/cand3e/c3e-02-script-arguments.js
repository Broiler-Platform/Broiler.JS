// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): R-3a-5: a Script has no arguments binding; an arrow at its top level reads none
var r = (() => typeof arguments)();
var s; try { s = String(arguments); } catch (e) { s = e.name; }
print("c3e-02-script-arguments => " + r + "|" + typeof arguments + "|" + s);
