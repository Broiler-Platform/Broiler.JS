__reached = true; function f() { try { return eval('if (0) new.target; "ok"'); } catch (e) { return e.name; } } f()
