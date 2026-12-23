function f() { return (() => { var h = () => { var b = eval("typeof arguments"); { function arguments() {} } return b + ":" + eval("typeof arguments"); }; { function arguments() {} } return h(); })(); }
print("3a-07-y04-eval-in-h => " + f());
/* =>
3a-07-y04-eval-in-h => function:function
*/
