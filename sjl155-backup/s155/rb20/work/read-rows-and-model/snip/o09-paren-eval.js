// [S] K5 (eval)(...) is a direct call
function f(a, b) { return (eval)("arguments.length"); }
function g() { var x = 7; return (eval)("x"); }
print("o09 " + f(1, 2) + " " + g());
