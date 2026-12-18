// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// DE2 order: GlobalDeclarationInstantiation creates function bindings first, then vars (declaredVarNames)
var td06b; function td06a() {} var td06c; let td06d = 1;
print("td-06-global-creation-order => " + Object.keys(globalThis).filter(function (k) { return /^td06/.test(k); }).join(","));
