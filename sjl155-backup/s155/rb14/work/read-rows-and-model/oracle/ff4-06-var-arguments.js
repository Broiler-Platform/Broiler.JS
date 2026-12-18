function f(a = 0) { var arguments; return typeof arguments; }
function g(a = 0, h = () => arguments) { var arguments = 1; return typeof h() + ',' + arguments; }
print(f() + ';' + g());
