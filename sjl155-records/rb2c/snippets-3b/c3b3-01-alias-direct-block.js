// SJL-15.5 B-1 redo, commit 3b snippet c3b3-01-alias-direct-block [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// The failing shape (B-1c2r's 16 e-annexb rows): a Script's block function f, a global-level direct eval of a block
// function f, then the Script reads f (typeof, call) and the global property.
{ function f() { return 1; } }
eval('{ function f() { return 2; } }');
print("c3b3-01-alias-direct-block => " + (typeof f + ':' + f() + ':' + globalThis.f()));
