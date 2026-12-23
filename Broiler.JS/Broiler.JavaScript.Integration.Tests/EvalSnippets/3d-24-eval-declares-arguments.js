function f() { eval("var arguments = 1"); return arguments; }
function g() { eval("function arguments() { return 2; }"); return typeof arguments; }
print("3d-24-eval-declares-arguments => " + f() + "," + g());
/* =>
3d-24-eval-declares-arguments => 1,function
*/
