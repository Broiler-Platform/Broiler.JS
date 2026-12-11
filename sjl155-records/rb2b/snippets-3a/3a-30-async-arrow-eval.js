// SJL-15.5 B-1 redo, commit 3a snippet 3a-30-async-arrow-eval [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// H-5 and F-3a-7: an async arrow (no frame-pop try, a heap frame) with its own direct eval.
var g = async (a) => { eval("var w = a"); return w + ":" + typeof w; };
g(4).then(function (v) { print("3a-30-async-arrow-eval => " + v); });
