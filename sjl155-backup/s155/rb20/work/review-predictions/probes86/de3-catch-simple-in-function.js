__reached = true; function f() { try { throw 1; } catch (x) { eval('var x = 3;'); return x; } } f()
