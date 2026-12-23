function f(a, g = function () { return a; }) { var a; var r = a; a = 2; return r + "," + a + "," + g(); }
print("3c-08-function-var-noinit-seeded => " + f(1));
/* =>
3c-08-function-var-noinit-seeded => 1,2,1
*/
