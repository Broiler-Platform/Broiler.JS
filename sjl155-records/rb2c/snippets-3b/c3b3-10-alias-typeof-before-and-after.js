// SJL-15.5 B-1 redo, commit 3b snippet c3b3-10-alias-typeof-before-and-after [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// typeof before the block function's evaluation (the undefined GlobalDeclarationInstantiation gives it) and after the eval.
var before = typeof f;
{ function f() { return 1; } }
eval('{ function f() { return 2; } }');
print("c3b3-10-alias-typeof-before-and-after => " + (before + ':' + typeof f + ':' + f()));
