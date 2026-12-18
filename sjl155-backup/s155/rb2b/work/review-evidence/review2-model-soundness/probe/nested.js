function f() { return (() => { eval("var arguments = 1"); return (() => { var r = typeof arguments; { function arguments(){} } return r + "|" + typeof arguments; })(); })(); }
print("N1 " + f(9));
function g() { return (() => { eval("var arguments = 1"); var h = () => { var r = typeof arguments; { function arguments(){} } return r; }; return h() + "|" + typeof arguments; })(); }
print("N2 " + g(9));
