function f(a, b = () => a) { var a = 2; return a + "," + b(); }
function g(a, h = () => a) { function a() {} return typeof a + "," + h(); }
var k = (a, b = () => a) => { var a = 2; return a + "," + b(); };
print("3d-05-separate-env-controls => " + f(1) + "|" + g(1) + "|" + k(1));
/* =>
3d-05-separate-env-controls => 2,1|function,1|2,1
*/
