// [S] CI-11 shape: delete arguments in a holder arrow
function f() { return (() => { { function arguments() {} } return delete arguments; })(); }
print("o22 " + f());
