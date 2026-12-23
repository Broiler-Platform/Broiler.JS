function f() { var g = () => { var b = typeof arguments; eval(""); { function arguments() {} } return b + "|" + typeof arguments; }; return g(); }
print("3a-33-holder-own-eval => " + f());
/* =>
3a-33-holder-own-eval => object|function
*/
