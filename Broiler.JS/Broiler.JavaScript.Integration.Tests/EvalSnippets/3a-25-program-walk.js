function f() { var g = () => { { function arguments() {} } var r = (0, eval)("typeof arguments"); return r; }; return g(); }
print("3a-25-program-walk => " + f());
/* =>
3a-25-program-walk => undefined
*/
