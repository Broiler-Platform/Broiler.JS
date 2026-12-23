function f(a = 0) { var r = typeof arguments; var arguments; { function arguments() {} } return r + "|" + typeof arguments; }
print("3a-41-nonsimple-var-arguments => " + f(1));
/* =>
3a-41-nonsimple-var-arguments => object|function
*/
