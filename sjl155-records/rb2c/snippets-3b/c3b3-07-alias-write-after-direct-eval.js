// SJL-15.5 B-1 redo, commit 3b snippet c3b3-07-alias-write-after-direct-eval [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Write-path control: a Script write to the alias after the direct eval, read back by name and as the property.
{ function f() { return 1; } }
eval('{ function f() { return 2; } }');
f = 5;
print("c3b3-07-alias-write-after-direct-eval => " + (f + ':' + globalThis.f));
