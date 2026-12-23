function f(a) { eval("var arguments = 9"); return arguments; }
function g() { return (() => { eval("var arguments = 3"); return arguments; })(); }
function h(a = 0) { eval("var arguments = 4"); return arguments; }
print("3e-11-eval-declares-arguments => " + f(1) + ":" + g() + ":" + h());
/* =>
3e-11-eval-declares-arguments => 9:3:4
*/
