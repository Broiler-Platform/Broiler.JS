// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// SC/DE1 with ForLoopPreparation: per-iteration bindings, a body function (Issue721), for-in/of
var fs = [];
for (let i = 0; i < 3; i++) fs.push(() => i);
var gs = [];
for (let j = 0; j < 2; j++) { function q() { return j; } gs.push(q); }
var hs = [];
for (const k of ["a", "b"]) { let m = k + k; hs.push(() => m); }
for (let p in { u: 1, v: 2 }) hs.push(() => p);
print("td-13-for-let-per-iteration => " + fs.map((f) => f()).join("") + "," + gs.map((g) => g()).join("") + "," + hs.map((h) => h()).join(""));
