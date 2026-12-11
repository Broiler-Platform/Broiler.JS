// SJL-15.5 B-1 redo, commit 3b snippet c3b3-03-alias-no-eval-control [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// No-eval control: a second Script block function f replaces the first through the alias.
{ function f() { return 1; } }
{ function f() { return 2; } }
print("c3b3-03-alias-no-eval-control => " + (typeof f + ':' + f() + ':' + globalThis.f()));
