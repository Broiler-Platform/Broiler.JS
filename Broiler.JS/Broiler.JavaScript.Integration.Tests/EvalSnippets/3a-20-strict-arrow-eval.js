function f() { "use strict"; var g = () => { eval("var z = 1"); return typeof z; }; return g(); }
print("3a-20-strict-arrow-eval => " + f());
/* =>
3a-20-strict-arrow-eval => undefined
*/
