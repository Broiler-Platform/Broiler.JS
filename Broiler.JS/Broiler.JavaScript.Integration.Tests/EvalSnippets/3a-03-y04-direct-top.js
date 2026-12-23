var src = "function f() { return (() => { var h = () => { var g = () => eval(\"typeof arguments\"); var b = g(); { function arguments() {} } return b + \":\" + g(); }; { function arguments() {} } return h(); })(); } f();";
print("3a-03-y04-direct-top => " + eval(src));
/* =>
3a-03-y04-direct-top => function:function
*/
