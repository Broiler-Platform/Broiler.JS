function f() { return (() => { eval("var arguments = 1"); return (() => { var r = typeof arguments; { function arguments() {} } return r + "|" + typeof arguments; })(); })(); }
print("3a-42-holder-under-arrow-eval => " + f(9));
/* =>
3a-42-holder-under-arrow-eval => number|function
*/
