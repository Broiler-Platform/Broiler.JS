function f(a = () => typeof arguments) { { function arguments() {} } return a() + "|" + typeof arguments; }
print("3a-12-nonsimple-param-closure => " + f());
/* =>
3a-12-nonsimple-param-closure => object|function
*/
