var y = "outer"; function f(p = eval("var y = 'param'"), q = () => y) { return q() + "|" + y; }
print("3a-23-eval-shadow-param => " + f() + "|" + y);
/* =>
3a-23-eval-shadow-param => param|param|outer
*/
