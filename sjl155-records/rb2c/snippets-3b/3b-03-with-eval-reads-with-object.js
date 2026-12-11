// SJL-15.5 B-1 redo, commit 3b snippet 3b-03-with-eval-reads-with-object [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Role of the lost 3b-04 control ('number:number'): a direct eval inside a with reads the with object's binding.
function f() { var x = 'a'; with ({ x: 1 }) { return typeof x + ':' + typeof eval('x'); } }
print("3b-03-with-eval-reads-with-object => " + (f()));
