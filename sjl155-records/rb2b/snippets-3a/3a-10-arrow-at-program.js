// SJL-15.5 B-1 redo, commit 3a snippet 3a-10-arrow-at-program [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// The same arrow at a Script's top level: no global arguments is made.
var r = (() => { { function arguments() {} } return typeof arguments; })();
print("3a-10-arrow-at-program => " + r + "|" + typeof arguments);
