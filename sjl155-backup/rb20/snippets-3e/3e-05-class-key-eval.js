// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF5 (scalar gate), FF3 (eager). A direct eval in a class's computed key and heritage reads the function's locals and arguments.
function f(a) { var k = "k"; var r; class C { static [r = eval("k + arguments[0]")] = 1; } return r; }
function g() { var B = class { static t() { return "h"; } }; class C extends eval("B") {} return C.t(); }
var s; try { s = g(); } catch (e) { s = e.name; }
var t; try { t = f("x"); } catch (e) { t = e.name; }
print("3e-05-class-key-eval => " + t + "|" + s);
