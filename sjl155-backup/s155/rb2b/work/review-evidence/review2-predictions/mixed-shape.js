function f() { var h = () => { var g = () => { eval(""); return typeof arguments; }; var b = g(); { function arguments() {} } return b + "|" + g(); }; return h(); }
print("mixed => " + f());
