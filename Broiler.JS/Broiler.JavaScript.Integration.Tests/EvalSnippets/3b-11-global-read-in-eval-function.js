function g() { eval('var y = 2'); return typeof Math + ':' + y; }
print("3b-11-global-read-in-eval-function => " + (g()));
/* =>
3b-11-global-read-in-eval-function => object:2
*/
