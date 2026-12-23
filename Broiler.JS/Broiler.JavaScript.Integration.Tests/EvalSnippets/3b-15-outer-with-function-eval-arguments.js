var o = { arguments: 1 };
with (o) { var f = function () { return typeof eval('arguments'); }; }
function g() { with (o) { return (function () { return typeof eval('arguments'); })(); } }
print("3b-15-outer-with-function-eval-arguments => " + (f() + ':' + g()));
/* =>
3b-15-outer-with-function-eval-arguments => object:object
*/
