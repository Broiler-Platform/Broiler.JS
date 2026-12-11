// SJL-15.5 B-1 redo, commit 3a snippet 3a-37-arrow-tail-depth [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Residual R-3a-2 [S] of this design, by M5's rule-(b) clause alone: a sloppy arrow with its own direct eval (no
// block function) in deep tail recursion.
function run() { var g = (n) => { if (n === 0) return eval("n"); return g(n - 1); }; return g(100000); }
var r; try { r = run(); } catch (e) { r = e.name; }
print("3a-37-arrow-tail-depth => " + r);
