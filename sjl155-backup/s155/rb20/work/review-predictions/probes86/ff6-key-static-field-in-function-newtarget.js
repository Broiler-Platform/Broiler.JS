__reached = true; function f() { try { class C { static [eval('if (0) new.target; "k"')] = 1; } return 'ok'; } catch (e) { return e.name; } } f()
