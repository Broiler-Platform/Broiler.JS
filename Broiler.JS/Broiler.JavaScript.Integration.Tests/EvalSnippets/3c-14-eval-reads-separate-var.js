function f(a, g = () => a) { var a = 2; return eval("a") + "," + g(); }
print("3c-14-eval-reads-separate-var => " + f(1));
/* =>
3c-14-eval-reads-separate-var => 2,1
*/
