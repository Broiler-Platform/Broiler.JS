// [S] eval in a nested class's computed key reads the enclosing function's arguments (model ArgumentsNeeded counts it)
function f() { class C { [eval("'k' + arguments.length")]() {} } return Object.getOwnPropertyNames(C.prototype)[1]; }
print("o10 " + f(1, 2, 3));
