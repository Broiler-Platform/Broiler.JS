// SJL-15.5 B-1 redo, commit 3d snippet 3d-26-escaped-declaration-names [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// declared names written with escapes: the list holds the cooked name where the source does not spell it (the bridge's NameSpan rule)
var \u0061b = 1;
function f() { var c\u0064 = 2; return cd; }
var r; { let \u0065e = 3; r = ee; }
function \u0067h() { return 4; }
print("3d-26-escaped-declaration-names => " + [ab, f(), r, gh()].join(","));
