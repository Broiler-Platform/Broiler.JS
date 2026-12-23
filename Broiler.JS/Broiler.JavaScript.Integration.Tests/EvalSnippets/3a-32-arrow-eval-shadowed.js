var x = "g"; function f() { var x = 1; var g = () => { eval("var x = 2"); return x; }; return g() + ":" + x; }
print("3a-32-arrow-eval-shadowed => " + f());
/* =>
3a-32-arrow-eval-shadowed => 2:1
*/
