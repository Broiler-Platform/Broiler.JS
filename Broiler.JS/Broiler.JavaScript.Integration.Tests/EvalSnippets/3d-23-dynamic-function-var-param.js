var f = Function("a", "var a; return a;");
var g = Function("a", "function a() {} return typeof a;");
var h = Function("a = 1", "var a; return a;");
var k = Function("a", "b", "var b = a + 1; return b;");
print("3d-23-dynamic-function-var-param => " + [f(5), g(1), h(), k(1, 9)].join(","));
/* =>
3d-23-dynamic-function-var-param => 5,function,1,2
*/
