// SJL-15.5 B-1 redo, commit 3b snippet 3b-08-eval-declares-undefined [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// The undefined fold read from the model (section 17's M5/M6): a sloppy function's direct eval declares var undefined,
// so its reference is Dynamic and is not folded.
function f() { eval('var undefined = 1'); return typeof undefined; }
print("3b-08-eval-declares-undefined => " + (f()));
