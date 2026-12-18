__reached = true; function f() { try { class C { [eval('if (0) arguments; "k"')] = 1; } return 'ok'; } catch (e) { return e.name; } } f()
