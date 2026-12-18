// [S] B.3.3 if-clause function declaration
function t() { var r0 = typeof g; if (true) function g() {} return r0 + ":" + typeof g; }
function u() { if (true) function g() {} let g = 2; return g; }
print("o14 " + t() + " " + u());
