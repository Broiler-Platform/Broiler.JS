function f(a) { var before = typeof a; function a() {} return before + "," + typeof a; }
function g([a]) { function a() {} return typeof a; }
print("3d-03-function-decl-param-single-env => " + f(1) + "," + g([1]));
/* =>
3d-03-function-decl-param-single-env => function,function,function
*/
