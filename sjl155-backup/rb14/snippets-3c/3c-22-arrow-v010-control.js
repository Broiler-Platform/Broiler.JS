// SJL-15.5 B-1 redo, commit 3c snippet 3c-22-arrow-v010-control [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// control: V010's shape in an arrow, already a body binding at R3
var h = (a, b = () => a) => { var a = 2; return a + "," + b(); };
print("3c-22-arrow-v010-control => " + h(1));
