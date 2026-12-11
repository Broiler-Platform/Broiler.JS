// SJL-15.5 B-1 redo, commit 3b snippet 3b-06-eval-own-var-nested-reader [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// M1 control (role of the lost 3b-15/16, recorded 'e'): a binding the eval boundary function declares itself, read
// from a nested function, is Static: no shadow.
var e = 'outer';
function g() { var e = 'e'; eval(''); return (function () { return e; })(); }
print("3b-06-eval-own-var-nested-reader => " + (g()));
