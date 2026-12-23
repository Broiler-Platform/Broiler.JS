function f() { var g = () => { eval("var arguments = 1"); return typeof arguments; }; return g() + ":" + typeof arguments; }
print("3a-17-arrow-eval-arguments => " + f(1));
/* =>
3a-17-arrow-eval-arguments => number:object
*/
