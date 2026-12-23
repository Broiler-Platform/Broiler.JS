function f(a = eval("var z = 1"), b = () => z) { var z = 2; return b() + "," + z; }
function g(a = 1, b = () => typeof y) { eval("var y = 3"); return b() + "," + y; }
print("3e-09-param-eval-vs-body => " + f() + "|" + g());
/* =>
3e-09-param-eval-vs-body => 1,2|undefined,3
*/
