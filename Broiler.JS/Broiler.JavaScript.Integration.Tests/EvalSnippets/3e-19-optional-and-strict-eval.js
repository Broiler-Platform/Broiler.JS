function f() { var v = "l"; return eval?.("typeof v"); }
function g() { "use strict"; var v = "s"; return eval("v"); }
print("3e-19-optional-and-strict-eval => " + f() + "|" + g());
/* =>
3e-19-optional-and-strict-eval => undefined|s
*/
