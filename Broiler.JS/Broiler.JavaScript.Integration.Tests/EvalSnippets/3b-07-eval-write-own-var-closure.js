function g() { var x = 1; eval('x = 5'); var h = function () { return x; }; return x + ':' + h(); }
print("3b-07-eval-write-own-var-closure => " + (g()));
/* =>
3b-07-eval-write-own-var-closure => 5:5
*/
