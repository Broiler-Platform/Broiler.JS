// [S] strict direct eval reads a local (model DirectEvalInBody false: non-strict only)
function f() { "use strict"; var x = 1; for (var i = 0; i < 3; i++) x += i; return eval("x"); }
class C { m() { var y = 5; return eval("y"); } }
print("o07 " + f() + " " + new C().m());
