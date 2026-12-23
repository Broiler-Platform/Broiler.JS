function f(a = 1, g = () => a) { eval("var a = 2"); return a + ":" + g(); }
print("3a-49-function-param-expr-own-param => " + f());
/* =>
3a-49-function-param-expr-own-param => 2:1
*/
