function f1(a = 1) { eval("var a = 2"); return a; }
print("P1 " + f1());
function f2(a = 1, g = () => a) { eval("var a = 2"); return a + ":" + g(); }
print("P2 " + f2());
function f3(a = 1) { eval("var a = 2"); return (() => a)(); }
print("P3 " + f3());
var h4 = (a = 1, g = () => a) => { eval("var a = 2"); return a + ":" + g(); };
print("P4 " + h4());
