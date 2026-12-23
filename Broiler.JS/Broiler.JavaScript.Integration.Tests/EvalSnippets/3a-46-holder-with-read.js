function f() { var o = {}; return (() => { { function arguments() {} } with (o) { return typeof arguments; } })(); }
print("3a-46-holder-with-read => " + f(9));
/* =>
3a-46-holder-with-read => function
*/
