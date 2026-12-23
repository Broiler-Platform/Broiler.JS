function f() { return (() => { var r = typeof arguments; { function arguments() {} } return r + "|" + typeof arguments; function arguments() { return 1; } })(); }
print("3a-40-arrow-top-function-arguments => " + f(1));
/* =>
3a-40-arrow-top-function-arguments => function|function
*/
