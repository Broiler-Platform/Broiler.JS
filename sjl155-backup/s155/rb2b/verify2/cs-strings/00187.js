/*S*/ for (const s of [0]) {}
var f = eval("/*E1*/ for (const a of [1]) {} (function () { return eval('/*E2*/ for (const b of [2]) {} 2'); })");
var r = [f()];
r.push(eval("/*E3*/ new Function('/*F1*/ for (const c of [3]) {} return 3')()"));
r.push((0, eval)("/*I1*/ for (const d of [4]) {} eval('/*E4*/ for (const e of [5]) {} 5')"));
r.join()