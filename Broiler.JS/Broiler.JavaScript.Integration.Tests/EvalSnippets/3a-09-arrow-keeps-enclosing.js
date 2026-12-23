function f() { var g = () => { { function arguments() {} } return typeof arguments; }; var r = g(); return r + "|" + typeof arguments; }
print("3a-09-arrow-keeps-enclosing => " + f(1));
/* =>
3a-09-arrow-keeps-enclosing => function|object
*/
