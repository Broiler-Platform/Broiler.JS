function f() { return (() => { var h = () => { var g = () => eval("typeof arguments"); var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return h(); })(); } f();
print("3a-01-y04 => " + f());
/* =>
3a-01-y04 => function:function
*/
