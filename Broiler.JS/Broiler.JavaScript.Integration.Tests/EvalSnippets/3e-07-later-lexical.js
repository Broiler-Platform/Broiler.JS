function f() { { { function g() { return 1; } } let g; } return typeof g; }
var r1 = f();
var r2 = eval("{ { function h() {} } let h; } typeof h");
print("3e-07-later-lexical => " + r1 + ":" + r2);
/* =>
3e-07-later-lexical => undefined:undefined
*/
