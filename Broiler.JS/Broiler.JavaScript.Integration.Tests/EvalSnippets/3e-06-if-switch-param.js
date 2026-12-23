function f(g) { if (true) function g() {} return typeof g; }
function h(g) { switch (1) { case 1: function g() {} } return typeof g; }
function k() { if (true) function g() {} return typeof g; }
print("3e-06-if-switch-param => " + f(1) + ":" + h(1) + ":" + k());
/* =>
3e-06-if-switch-param => number:number:function
*/
