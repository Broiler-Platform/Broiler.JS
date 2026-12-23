function f() { return (() => { eval("var arguments = 1"); with ({}) { return typeof arguments; } })() + "|" + typeof arguments; }
print("3a-45-arrow-eval-arguments-with => " + f(9));
/* =>
3a-45-arrow-eval-arguments-with => number|object
*/
