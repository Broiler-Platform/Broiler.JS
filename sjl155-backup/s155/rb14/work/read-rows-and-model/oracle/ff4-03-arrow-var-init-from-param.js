var g = (a, b = () => a) => { var a; return a + ',' + b(); };
var h = (a) => { var a; return a; };
print(g(1) + ';' + h(7));
