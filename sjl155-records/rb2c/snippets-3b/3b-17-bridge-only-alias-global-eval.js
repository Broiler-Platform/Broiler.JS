// SJL-15.5 B-1 redo, commit 3b snippet 3b-17-bridge-only-alias-global-eval [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// DIAG (RB-2c review; residual R-3b-13): a block function whose Annex B alias the model refuses (a later let f in an
// enclosing block) but the bridge admits, then a global-level direct eval makes the global f: 3a reads VisitProgram's
// binding, 3b's Global answer the run-time lookup (globalVars first). 3b unpredicted.
{ { function f() { return 1; } } let f; }
eval('{ function f() { return 2; } }');
print("3b-17-bridge-only-alias-global-eval => " + (typeof f + ':' + f()));
