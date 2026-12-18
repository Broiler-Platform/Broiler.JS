function w1() { return (() => { eval("var arguments = 1"); with ({}) { return typeof arguments; } })() + "|" + typeof arguments; }
print("W1 " + w1(9));
function w2() { var o = {}; return (() => { { function arguments(){} } with (o) { return typeof arguments; } })(); }
print("W2 " + w2(9));
function w3() { var x = 0; return (() => { eval("var x = 1"); with ({}) { return x; } })() + "|" + x; }
print("W3 " + w3());
