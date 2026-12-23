function f() { return (() => { var h = () => { var g = () => eval("typeof arguments === 'object' ? 'object' + arguments.length : typeof arguments"); var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); }
print("3a-04-y04-args => " + f(7, 8));
/* =>
3a-04-y04-args => function:function
*/
