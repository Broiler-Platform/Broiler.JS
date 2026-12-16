// SJL-15.5 B-1 redo, commit 3d snippet 3d-25-generator-separate-seed [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// R-3c-2's traced input: a generator's separate binding is seeded at the first next(), not at the call
var leak; function* g(a = 1, b = (leak = () => { a = 9; })) { var a; yield a; }
var it = g(); leak(); var first = it.next().value;
var leak2; function* g2(a = 1, b = (leak2 = () => { a = 9; })) { var a; yield a; yield a; }
var it2 = g2(); var x1 = it2.next().value; leak2(); var x2 = it2.next().value;
print("3d-25-generator-separate-seed => " + first + "|" + x1 + "," + x2);
