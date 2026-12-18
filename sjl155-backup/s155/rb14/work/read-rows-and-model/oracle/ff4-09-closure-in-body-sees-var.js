function f(a, b = () => a) { var a = 2; var c = () => a; a = 3; return c() + ',' + b(); }
print(f(1));
