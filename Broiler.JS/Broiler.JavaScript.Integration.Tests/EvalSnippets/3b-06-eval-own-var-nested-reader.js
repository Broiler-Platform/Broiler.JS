var e = 'outer';
function g() { var e = 'e'; eval(''); return (function () { return e; })(); }
print("3b-06-eval-own-var-nested-reader => " + (g()));
/* =>
3b-06-eval-own-var-nested-reader => e
*/
