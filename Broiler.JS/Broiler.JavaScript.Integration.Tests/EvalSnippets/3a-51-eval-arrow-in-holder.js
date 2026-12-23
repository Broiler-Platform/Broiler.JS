function f() { var h = () => { var g = () => { eval(""); return typeof arguments; }; var b = g(); { function arguments() {} } return b + "|" + g(); }; return h(); }
print("3a-51-eval-arrow-in-holder => " + f(1));
/* =>
3a-51-eval-arrow-in-holder => object|function
*/
