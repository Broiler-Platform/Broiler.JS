// SJL-15.5 B-1 redo, commit 3b snippet 3b-09-host-argument-names [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// IsHostArgumentName (M6, M8): the Function constructor's parameter names, undefined among them, keep their storage.
var h = new Function('a', 'undefined', 'return a + ":" + typeof undefined;');
print("3b-09-host-argument-names => " + (h(1, 2)));
