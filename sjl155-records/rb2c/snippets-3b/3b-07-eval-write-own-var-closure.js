// SJL-15.5 B-1 redo, commit 3b snippet 3b-07-eval-write-own-var-closure [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// M1 control (role of the lost 3b-17/18, recorded '5:5'): the eval writes the function's own var; the function and a
// closure read it.
function g() { var x = 1; eval('x = 5'); var h = function () { return x; }; return x + ':' + h(); }
print("3b-07-eval-write-own-var-closure => " + (g()));
