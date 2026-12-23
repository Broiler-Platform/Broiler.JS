function f(a) { { function arguments() {} } a = 7; return typeof arguments + "|" + a; }
function g(a) { var t = arguments[0]; { function arguments() {} } return t + "|" + typeof arguments; }
print("3e-14-block-arguments-mapped => " + f(1) + ":" + g(6));
/* =>
3e-14-block-arguments-mapped => function|7:6|function
*/
