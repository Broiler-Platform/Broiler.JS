// SJL-15.5 B-1 redo, commit 3c snippet 3c-12-async-v010 [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// V010's shape in an async function (moves) and an async arrow (already a body binding: unmoved field)
async function f(a, b = function () { return a; }) { var a = 2; await null; return a + "," + b(); }
var h = async (a, b = () => a) => { var a = 3; return a + "," + b(); };
f(1).then(function (v) { return h(1).then(function (w) { print("3c-12-async-v010 => " + v + "|" + w); }); });
