function f() { function arguments() { return 1; } return eval("typeof arguments"); }
function g() { let arguments = 7; return eval("arguments"); }
print("3e-28-arguments-null-eval => " + f() + "|" + g());
/* =>
3e-28-arguments-null-eval => function|7
*/
