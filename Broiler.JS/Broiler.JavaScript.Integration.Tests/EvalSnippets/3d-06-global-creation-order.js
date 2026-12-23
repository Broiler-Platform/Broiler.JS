var td06b; function td06a() {} var td06c; let td06d = 1;
print("3d-06-global-creation-order => " + Object.keys(globalThis).filter(function (k) { return /^td06/.test(k); }).join(","));
/* =>
3d-06-global-creation-order => td06a,td06b,td06c
*/
