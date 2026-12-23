function f() { return eval("(() => { var r = typeof arguments; { function arguments() {} } return r + '|' + typeof arguments; })()"); }
print("3a-50-eval-code-holder => " + f(1));
/* =>
3a-50-eval-code-holder => undefined|function
*/
