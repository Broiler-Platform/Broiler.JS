// SJL-15.5 B-1 redo, commit 3b snippet c3b3-06-alias-under-function-eval [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Pins change (b): a function whose own direct eval declares var f reads the eval's f, not the alias; a function
// without eval reads the alias; an arrow inside a function with eval reads that function's f; the Script reads the alias.
{ function f() { return 1; } }
function g() { eval('var f = function () { return 3; }'); return f(); }
function k() { return f(); }
function m() { eval('var f = function () { return 4; }'); return (() => f())(); }
print("c3b3-06-alias-under-function-eval => " + (g() + ':' + k() + ':' + m() + ':' + f()));
