function f() { return (() => { var r = typeof arguments; var arguments; { function arguments() {} } return r + "|" + typeof arguments; })(); }
print("3a-39-arrow-var-arguments => " + f(1));
/* =>
3a-39-arrow-var-arguments => undefined|function
*/
