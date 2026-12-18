// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): DX3: a direct eval in a nested class's computed key and heritage reads the function's local and arguments
function f(a) { var k = "k"; var r; class C { static [r = eval("k + arguments[0]")] = 1; } return r; }
function g() { var B = class { static t() { return "h"; } }; class C extends eval("B") {} return C.t(); }
var s; try { s = g(); } catch (e) { s = e.name; }
print("c3e-05-class-key-eval => " + f("x") + "|" + s);
