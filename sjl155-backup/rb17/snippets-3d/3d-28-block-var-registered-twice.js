// SJL-15.5 B-1 redo, commit 3d snippet 3d-28-block-var-registered-twice [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a var declared in several blocks of one function (one binding), with the numeric tier in reach
function f() { var x = 1; { var x = 2; } { var x; } return x; }
function g() { var n = 0; for (var i = 0; i < 3; i++) { var n = n + i; } return n; }
function k() { var s = 0; { var t = 5; } { s = t + 1; } return s; }
print("3d-28-block-var-registered-twice => " + f() + "," + g() + "," + k());
