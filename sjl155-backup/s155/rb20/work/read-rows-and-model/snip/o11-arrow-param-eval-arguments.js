// [S] eval in an arrow's parameters reads the enclosing function's arguments
function f(a) { return ((b = eval("arguments")) => b.length + ":" + b[0])(); }
print("o11 " + f(9, 8));
