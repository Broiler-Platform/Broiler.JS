// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): K1 (a later lexical declaration): an enclosing block's later let withholds the alias, in a function and in eval code
function f() { { { function g() { return 1; } } let g; } return typeof g; }
var r1 = f();
var r2 = eval("{ { function h() {} } let h; } typeof h");
print("c3e-07-later-lexical => " + r1 + ":" + r2);
