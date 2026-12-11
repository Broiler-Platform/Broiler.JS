// SJL-15.5 B-1 redo, commit 3a snippet 3a-24-tail-depth [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Residual R-3a-2 [S] of this design: deep tail recursion in a frame M5 holds, here by the holder clause alone (g has
// no direct eval of its own; the eval stands in a nested arrow). 77a's "X3-K tail form c3a3-07 (made by patch 03)" is
// [LOST]; that this is its kind is an inference.
function run() { var g = (n) => { { function arguments() {} } if (n === 0) return (() => eval("typeof arguments"))(); return g(n - 1); }; return g(100000); }
var r; try { r = run(); } catch (e) { r = e.name; }
print("3a-24-tail-depth => " + r);
