// SJL-15.5 B-1 redo, commit 3b snippet c3b3-02-alias-indirect-block [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Indirect-eval control of c3b3-01: no direct-eval overlay.
{ function f() { return 1; } }
(0, eval)('{ function f() { return 2; } }');
print("c3b3-02-alias-indirect-block => " + (typeof f + ':' + f() + ':' + globalThis.f()));
