// SJL-15.5 B-1 redo, commit 3c snippet 3c-21-kinds-behaviour-control [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// control: generator, async, async generator and generator method bodies (the suspendable rewrite, if/try in generators)
function* g(x) { if (x) { yield 1; } try { yield 2; } finally { yield 3; } }
async function a(x) { try { await null; return x; } finally { } }
async function* ag() { yield 1; return 2; }
var o = { *m() { yield* [4, 5]; } };
(async function () {
  var v = await a(7);
  var it = ag(); var s1 = await it.next(); var s2 = await it.next();
  print("3c-21-kinds-behaviour-control => " + [...g(true)].join("") + ":" + v + ":" + s1.value + s2.value + s2.done + ":" + [...o.m()].join(""));
})();
