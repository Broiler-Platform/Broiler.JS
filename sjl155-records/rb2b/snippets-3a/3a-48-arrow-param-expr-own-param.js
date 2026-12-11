// SJL-15.5 B-1 redo, commit 3a snippet 3a-48-arrow-param-expr-own-param [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// An arrow with parameter expressions: its body eval's var a meets its own parameter (FDI step 28, FF4's row).
var h = (a = 1, g = () => a) => { eval("var a = 2"); return a + ":" + g(); };
print("3a-48-arrow-param-expr-own-param => " + h());
