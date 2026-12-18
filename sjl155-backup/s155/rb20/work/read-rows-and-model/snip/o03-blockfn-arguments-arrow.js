// [S] arrow inside function: arrow has no arguments; block fn arguments creates arrow var binding
function f() { return (() => { var r0 = typeof arguments; { function arguments() {} } return r0 + ":" + typeof arguments; })(); }
print("o03 " + f(1));
