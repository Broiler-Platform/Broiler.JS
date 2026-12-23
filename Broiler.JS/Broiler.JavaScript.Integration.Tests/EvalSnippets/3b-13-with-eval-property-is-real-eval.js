function f() { var a = 1; with ({ eval: eval, a: -1 }) { return eval('a'); } }
print("3b-13-with-eval-property-is-real-eval => " + (f()));
/* =>
3b-13-with-eval-property-is-real-eval => -1
*/
