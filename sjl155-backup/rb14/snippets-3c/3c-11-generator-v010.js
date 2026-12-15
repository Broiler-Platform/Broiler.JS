// SJL-15.5 B-1 redo, commit 3c snippet 3c-11-generator-v010 [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// V010's shape in a generator (the state-machine rewrite of the new body binding)
function* g(a, b = function () { return a; }) { var a = 2; yield a + "," + b(); }
print("3c-11-generator-v010 => " + g(1).next().value);
