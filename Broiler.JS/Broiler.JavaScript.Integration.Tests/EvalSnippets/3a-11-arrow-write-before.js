function f() { var g = () => { arguments = 5; { function arguments() {} } return typeof arguments; }; var r = g(); return r + "|" + typeof arguments; }
print("3a-11-arrow-write-before => " + f());
/* =>
3a-11-arrow-write-before => function|number
*/
