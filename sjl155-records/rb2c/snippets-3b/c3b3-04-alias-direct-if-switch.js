// SJL-15.5 B-1 redo, commit 3b snippet c3b3-04-alias-direct-if-switch [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// The if-clause and switch shapes of the failing family, one alias each.
{ function f() { return 1; } }
eval('if (true) function f() { return 2; }');
{ function g() { return 1; } }
eval('switch (0) { case 0: function g() { return 2; } }');
print("c3b3-04-alias-direct-if-switch => " + (f() + ':' + g()));
