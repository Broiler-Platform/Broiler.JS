var x = 1; function f(a = () => x) { eval("var x = 2"); return a() + ":" + x; }
print("param => " + f());
