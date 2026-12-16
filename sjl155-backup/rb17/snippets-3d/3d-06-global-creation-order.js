// SJL-15.5 B-1 redo, commit 3d snippet 3d-06-global-creation-order [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// the order the Script creates its global var and function bindings in (source order of the list)
var td06b; function td06a() {} var td06c; let td06d = 1;
print("3d-06-global-creation-order => " + Object.keys(globalThis).filter(function (k) { return /^td06/.test(k); }).join(","));
