function f() { var g = () => { eval("var x = 2"); var h = () => eval("x"); return h(); }; return g(); }
print("3a-36-tail-frame-eval-var => " + f());
/* =>
3a-36-tail-frame-eval-var => 2
*/
