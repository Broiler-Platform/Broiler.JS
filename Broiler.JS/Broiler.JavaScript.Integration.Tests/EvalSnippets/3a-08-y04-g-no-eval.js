function f() { return (() => { var h = () => { var g = () => typeof arguments; var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); }
print("3a-08-y04-g-no-eval => " + f());
/* =>
3a-08-y04-g-no-eval => function:function
*/
