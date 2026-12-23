function f(a) { var g = () => { var arguments = 5; return eval("arguments"); }; return g(); }
function h(a) { var k = () => eval("arguments[0]"); return k(); }
print("3d-29-arrow-body-declares-arguments => " + f(1) + "," + h(7));
/* =>
3d-29-arrow-body-declares-arguments => 5,7
*/
