__reached = true; class A { #a; m() { try { class B extends (eval('if (0) #a in {}; Object')) {} return 'ok'; } catch (e) { return e.name; } } } new A().m()
