function f() { var before = typeof arguments; { function arguments() {} } return before + "|" + typeof arguments + "|" + eval("typeof arguments"); }
print("3a-14-function-copy-out => " + f());
/* =>
3a-14-function-copy-out => object|function|function
*/
