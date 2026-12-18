// [S] non-simple list (model: BlockFunctionAlias, holder, dynamic)
function f(a = 1) { var r0 = typeof arguments; { function arguments() {} } return r0 + ":" + typeof arguments; }
print("o02 " + f());
