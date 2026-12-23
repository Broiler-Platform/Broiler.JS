function f() { return ((a = eval("var arguments = 1")) => { var r = typeof arguments; { function arguments() {} } return r + "|" + typeof arguments; })(); }
print("3a-44-holder-param-eval => " + f(9));
/* =>
3a-44-holder-param-eval => number|function
*/
