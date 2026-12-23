function f() { eval('var undefined = 1'); return typeof undefined; }
print("3b-08-eval-declares-undefined => " + (f()));
/* =>
3b-08-eval-declares-undefined => number
*/
