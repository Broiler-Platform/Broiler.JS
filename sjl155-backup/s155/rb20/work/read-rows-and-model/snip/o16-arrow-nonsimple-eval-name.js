// [S] R-3c-7: a non-simple arrow's block function named eval / arguments
var a = (x = 1) => { var r0 = typeof eval; { function eval() {} } return r0 + ":" + typeof eval; };
var b = function () { return ((x = 1) => { { function arguments() {} } return typeof arguments; })(); };
print("o16 " + a() + " " + b());
