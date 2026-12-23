function f() { var g = (a = () => typeof arguments) => { { function arguments() {} } return a() + "|" + typeof arguments; }; return g(); }
print("3a-34-arrow-param-closure => " + f());
/* =>
3a-34-arrow-param-closure => object|function
*/
