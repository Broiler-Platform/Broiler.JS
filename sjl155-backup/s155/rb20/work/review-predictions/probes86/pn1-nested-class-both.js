__reached = true; class A { #a; m() { class B { #b; n() { try { return eval('if (0) #a in {}; if (0) #b in {}; "ok"'); } catch (e) { return e.name; } } } return new B().n(); } } new A().m()
