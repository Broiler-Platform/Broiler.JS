function f(a) { var k = "k"; var r; class C { static [r = eval("k + arguments[0]")] = 1; } return r; }
function g() { var B = class { static t() { return "h"; } }; class C extends eval("B") {} return C.t(); }
var s; try { s = g(); } catch (e) { s = e.name; }
var t; try { t = f("x"); } catch (e) { t = e.name; }
print("3e-05-class-key-eval => " + t + "|" + s);
/* =>
3e-05-class-key-eval => kx|h
*/
