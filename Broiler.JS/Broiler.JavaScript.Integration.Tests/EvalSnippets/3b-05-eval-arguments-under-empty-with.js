function f() { with ({}) { return typeof eval('arguments'); } }
print("3b-05-eval-arguments-under-empty-with => " + (f()));
/* =>
3b-05-eval-arguments-under-empty-with => object
*/
