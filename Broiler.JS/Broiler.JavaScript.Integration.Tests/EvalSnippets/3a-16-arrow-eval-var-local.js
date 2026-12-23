var x = "g"; function f() { var x = 1; var g = () => { eval("var x = 2"); return eval("x"); }; return g() + ":" + x; }
print("3a-16-arrow-eval-var-local => " + f());
/* =>
3a-16-arrow-eval-var-local => 2:1
*/
