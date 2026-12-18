__reached = true; function f() { try { return eval('if (0) #p in {}; "ok"'); } catch (e) { return e.name; } } f()
