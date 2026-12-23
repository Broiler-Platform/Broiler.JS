var src = "function f() { return (() => { var h = () => { var g = () => eval(\"typeof arguments\"); var b = g(); { function arguments() {} } return b + \":\" + g(); }; { function arguments() {} } return h(); })(); } f();";
print("3a-02-y04-indirect => " + (0, eval)(src));
/* =>
3a-02-y04-indirect => function:function
*/
