var fs = [];
for (let i = 0; i < 3; i++) fs.push(() => i);
var gs = [];
for (let j = 0; j < 2; j++) { function q() { return j; } gs.push(q); }
var hs = [];
for (const k of ["a", "b"]) { let m = k + k; hs.push(() => m); }
for (let p in { u: 1, v: 2 }) hs.push(() => p);
print("3d-13-for-let-per-iteration => " + fs.map((f) => f()).join("") + "," + gs.map((g) => g()).join("") + "," + hs.map((h) => h()).join(""));
/* =>
3d-13-for-let-per-iteration => 012,01,aabbuv
*/
