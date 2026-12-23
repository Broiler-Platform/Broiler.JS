function f() { return (() => { var h = () => { var g = () => eval("typeof arguments"); var b = g(); return b + ":" + g(); }; { function arguments() {} } return h(); })(); }
print("3a-06-y04-h-plain => " + f());
/* =>
3a-06-y04-h-plain => function:function
*/
