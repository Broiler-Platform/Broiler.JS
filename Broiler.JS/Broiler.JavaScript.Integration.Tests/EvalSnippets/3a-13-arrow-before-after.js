function f() { var g = (a) => { var before = typeof arguments; { function arguments() {} } return before + "|" + typeof arguments; }; return g(1); }
print("3a-13-arrow-before-after => " + f());
/* =>
3a-13-arrow-before-after => object|function
*/
