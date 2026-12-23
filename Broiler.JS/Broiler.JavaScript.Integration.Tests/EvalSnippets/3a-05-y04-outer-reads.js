function f() { return (() => { var own = typeof arguments; var h = () => { var g = () => eval("typeof arguments"); var b = g(); { function arguments() {} } return b + ":" + g(); }; { function arguments() {} } return own + "|" + h(); })(); }
print("3a-05-y04-outer-reads => " + f());
/* =>
3a-05-y04-outer-reads => object|function:function
*/
