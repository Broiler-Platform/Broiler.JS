var g = (a, b = () => a) => { var a = 2; return a + ',' + b(); };
print(g(1));
