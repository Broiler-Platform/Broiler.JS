// SJL-15.5 B-1 redo, commit 3b snippet 3b-16-with-eval-this-unchanged [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Control of 3.4 item 2: a direct eval under with keeps the caller's this (the with object supplying %eval%, or no eval
// property at all); only an ordinary call's this is the with object.
var o = { eval: eval, tag: 'o' };
function f() { with (o) { return (eval('this') === o) + ':' + (eval('this') === globalThis); } }
var p = { tag: 'p' };
function g() { with (p) { return typeof eval('this.tag'); } }
print("3b-16-with-eval-this-unchanged => " + (f() + ':' + g.call({ tag: 1 })));
