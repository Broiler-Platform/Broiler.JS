function f(a, b = function () { return a; }) { var a = 2; return a + ',' + b(); }
print(f(1));
