// rb20 rows-and-model reader [S]: B.3.2 block function named arguments, sloppy non-arrow, simple list (model: alias = Arguments binding)
function f(a) { { function arguments() {} } return typeof arguments; }
print("o01 " + f(1));
