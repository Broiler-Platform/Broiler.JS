var h = (a = 1, g = () => a) => { eval("var a = 2"); return a + ":" + g(); };
print("3a-48-arrow-param-expr-own-param => " + h());
/* =>
3a-48-arrow-param-expr-own-param => 2:1
*/
