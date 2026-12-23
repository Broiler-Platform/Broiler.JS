var fs = [];
for (let i = 0; i < 3; i++) { if (i === 1) continue; function q() { return i; } fs.push(q); }
var gs = [];
for (let j = 0; j < 2; j++, gs.push(function () { return j; })) { }
var r = [];
for (const x of [1]) { const x = 5; { function w() {} } r.push(typeof w, x); }
class S { static { var sv = 1; { var sn = sv + 1; let sl = 3; S.out = sn + sl; } } }
print("3d-31-for-copy-back-nested-static => " + fs.map(function (f) { return f(); }).join("") + "," + gs.map(function (g) { return g(); }).join("") + "," + r.join(":") + "," + S.out);
/* =>
3d-31-for-copy-back-nested-static => 02,12,function:5,5
*/
