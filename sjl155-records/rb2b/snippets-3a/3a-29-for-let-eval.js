// SJL-15.5 B-1 redo, commit 3a snippet 3a-29-for-let-eval [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// H-1: the for-loop pass reuses a real token's offset for its temporaries; a direct eval reads the per-iteration binding.
var r = []; for (let i = 0; i < 3; i++) { r.push(() => eval("i")); }
print("3a-29-for-let-eval => " + r.map(function (g) { return g(); }).join());
