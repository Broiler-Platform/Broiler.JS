function* g(x) { if (x) { yield 1; } try { yield 2; } finally { yield 3; } }
async function a(x) { try { await null; return x; } finally { } }
async function* ag() { yield 1; return 2; }
var o = { *m() { yield* [4, 5]; } };
(async function () {
  var v = await a(7);
  var it = ag(); var s1 = await it.next(); var s2 = await it.next();
  print("3c-21-kinds-behaviour-control => " + [...g(true)].join("") + ":" + v + ":" + s1.value + s2.value + s2.done + ":" + [...o.m()].join(""));
})();
/* =>
3c-21-kinds-behaviour-control => 123:7:12true:45
*/
