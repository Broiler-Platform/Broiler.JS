function f() { var g = () => { eval("var arguments = 1"); var h = () => { var b = typeof arguments; { function arguments() {} } return b + "|" + typeof arguments; }; return h(); }; return g(); }
print("mixed2 => " + f(9));
