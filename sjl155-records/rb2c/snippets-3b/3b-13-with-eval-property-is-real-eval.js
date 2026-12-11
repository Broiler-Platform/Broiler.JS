// SJL-15.5 B-1 redo, commit 3b snippet 3b-13-with-eval-property-is-real-eval [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// With control: the with object's eval is %eval%, so the call is still a direct eval and reads the with object's a.
function f() { var a = 1; with ({ eval: eval, a: -1 }) { return eval('a'); } }
print("3b-13-with-eval-property-is-real-eval => " + (f()));
