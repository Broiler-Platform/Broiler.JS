function f(a) { "use strict"; var v = a; return eval("v + arguments.length"); }
print("3e-04-strict-eval-reads-local => " + f(1, 2));
/* =>
3e-04-strict-eval-reads-local => 3
*/
