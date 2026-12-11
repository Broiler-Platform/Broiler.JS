// SJL-15.5 B-1 redo, commit 3b snippet 3b-10-alias-update-delete-under-function-eval [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// DIAG, the latent shape (B-1c2s review CS4; R-3b-8): f++ and delete f of a Script alias in a function whose own direct
// eval declares var f take TryGetStaticIdentifierVariable directly, so they reach the alias's storage (3a's lowering).
{ function f() { return 1; } }
function g() { eval('var f = 5'); f++; return f; }
function h() { eval('var f = 7'); var r = delete f; return r + ':' + typeof f; }
print("3b-10-alias-update-delete-under-function-eval => " + (g() + ':' + typeof f + ':' + h() + ':' + typeof f));
