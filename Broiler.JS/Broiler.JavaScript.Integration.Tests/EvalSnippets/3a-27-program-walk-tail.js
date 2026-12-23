function f() { var g = () => { { function arguments() {} } if (0) eval(""); return (0, eval)("typeof arguments"); }; return g(); }
print("3a-27-program-walk-tail => " + f());
/* =>
3a-27-program-walk-tail => undefined
*/
