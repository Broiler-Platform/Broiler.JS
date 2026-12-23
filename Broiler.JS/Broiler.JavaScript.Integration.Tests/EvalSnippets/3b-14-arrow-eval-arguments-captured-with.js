function f() { with ({ arguments: 1 }) { return (() => typeof eval('arguments'))(); } }
print("3b-14-arrow-eval-arguments-captured-with => " + (f()));
/* =>
3b-14-arrow-eval-arguments-captured-with => number
*/
