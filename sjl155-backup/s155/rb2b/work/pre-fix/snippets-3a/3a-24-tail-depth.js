// SJL-15.5 B-1 redo, commit 3a snippet 3a-24-tail-depth [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// X3-K tail form (77a: c3a3-07, made by patch 03), re-derived [S]: tail recursion in a held holder.
function run() { var g = (n) => { { function arguments() {} } if (n === 0) return eval("typeof arguments"); return g(n - 1); }; return g(100000); }
var r; try { r = run(); } catch (e) { r = e.name; }
print("3a-24-tail-depth => " + r);
