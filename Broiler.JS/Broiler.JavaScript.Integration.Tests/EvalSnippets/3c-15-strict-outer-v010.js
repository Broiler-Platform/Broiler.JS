function outer() { "use strict"; function f(a, b = function () { return a; }) { var a = 2; return a + "," + b(); } return f(1); }
print("3c-15-strict-outer-v010 => " + outer());
/* =>
3c-15-strict-outer-v010 => 2,1
*/
