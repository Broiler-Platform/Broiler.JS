function f() { with ({ arguments: 1 }) { return typeof eval('arguments'); } }
print("3b-04-eval-arguments-under-with => " + (f()));
/* =>
3b-04-eval-arguments-under-with => number
*/
