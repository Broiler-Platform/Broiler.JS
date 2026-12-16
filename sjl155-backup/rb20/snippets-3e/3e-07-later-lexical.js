// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): AB1 (K1 a later lexical declaration). A later let in an enclosing block withholds the alias; read by typeof, so unobservable.
function f() { { { function g() { return 1; } } let g; } return typeof g; }
var r1 = f();
var r2 = eval("{ { function h() {} } let h; } typeof h");
print("3e-07-later-lexical => " + r1 + ":" + r2);
