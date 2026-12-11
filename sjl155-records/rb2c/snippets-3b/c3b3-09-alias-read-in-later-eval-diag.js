// SJL-15.5 B-1 redo, commit 3b snippet c3b3-09-alias-read-in-later-eval-diag [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// DIAG (R-3b-12's discriminator): field 1 a control; fields 2 and 3 read the alias from a second direct eval's code
// and from indirect eval code, which the fix does not reach: 2:2:2 one cell, 2:2:1 a second registered cell.
{ function f(){return 1} } eval('{ function f(){return 2} }');
print("c3b3-09-alias-read-in-later-eval-diag => " + (f() + ':' + eval('f()') + ':' + (0, eval)('f()')));
