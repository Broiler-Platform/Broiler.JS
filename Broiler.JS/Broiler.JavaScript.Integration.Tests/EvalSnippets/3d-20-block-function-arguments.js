function f() { { function arguments() {} } return typeof arguments; }
function g() { var before = typeof arguments; { function arguments() {} } return before; }
print("3d-20-block-function-arguments => " + f() + "," + g());
/* =>
3d-20-block-function-arguments => function,object
*/
