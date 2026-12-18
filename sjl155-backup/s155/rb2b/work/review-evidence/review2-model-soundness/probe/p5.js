function f(){ return ((a = eval("var arguments = 1")) => { var r = typeof arguments; { function arguments(){} } return r + "|" + typeof arguments; })(); }
print("P5 " + f(9));
