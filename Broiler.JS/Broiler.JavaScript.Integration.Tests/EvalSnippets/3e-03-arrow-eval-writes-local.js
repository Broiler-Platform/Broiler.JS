function f() { var x = 1; (() => eval("x = 2"))(); return x; }
function g(a) { (() => eval("a = 5"))(); return a + ":" + arguments[0]; }
print("3e-03-arrow-eval-writes-local => " + f() + "|" + g(1));
/* =>
3e-03-arrow-eval-writes-local => 2|5:5
*/
