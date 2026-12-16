// SJL-15.5 B-1 redo, commit 3d snippet 3d-13-for-let-per-iteration [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// the for-loop pass's per-iteration block: head bindings, a spliced body's function (Issue721), for-in and for-of
var fs = [];
for (let i = 0; i < 3; i++) fs.push(() => i);
var gs = [];
for (let j = 0; j < 2; j++) { function q() { return j; } gs.push(q); }
var hs = [];
for (const k of ["a", "b"]) { let m = k + k; hs.push(() => m); }
for (let p in { u: 1, v: 2 }) hs.push(() => p);
print("3d-13-for-let-per-iteration => " + fs.map((f) => f()).join("") + "," + gs.map((g) => g()).join("") + "," + hs.map((h) => h()).join(""));
