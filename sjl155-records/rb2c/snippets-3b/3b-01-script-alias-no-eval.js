// SJL-15.5 B-1 redo, commit 3b snippet 3b-01-script-alias-no-eval [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Role of the lost 3b-21 (a Script alias with no eval, recorded 'function:1'): RS3's Global answer with the alias's storage.
{ function f() { return 1; } }
print("3b-01-script-alias-no-eval => " + (typeof f + ':' + f()));
