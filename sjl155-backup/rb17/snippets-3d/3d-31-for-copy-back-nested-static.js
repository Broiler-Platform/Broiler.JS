// SJL-15.5 B-1 redo, commit 3d snippet 3d-31-for-copy-back-nested-static [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// the for-loop pass's other per-iteration shapes: the copy-back try/finally (a continue; a closure in the update), the nested body that shadows a head name, and a static block's nested block and var
var fs = [];
for (let i = 0; i < 3; i++) { if (i === 1) continue; function q() { return i; } fs.push(q); }
var gs = [];
for (let j = 0; j < 2; j++, gs.push(function () { return j; })) { }
var r = [];
for (const x of [1]) { const x = 5; { function w() {} } r.push(typeof w, x); }
class S { static { var sv = 1; { var sn = sv + 1; let sl = 3; S.out = sn + sl; } } }
print("3d-31-for-copy-back-nested-static => " + fs.map(function (f) { return f(); }).join("") + "," + gs.map(function (g) { return g(); }).join("") + "," + r.join(":") + "," + S.out);
