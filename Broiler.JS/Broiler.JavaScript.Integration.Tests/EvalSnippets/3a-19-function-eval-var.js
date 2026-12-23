var x = "outer"; function f() { eval('var x = "inner"'); return x; }
print("3a-19-function-eval-var => " + f() + "|" + x);
/* =>
3a-19-function-eval-var => inner|outer
*/
