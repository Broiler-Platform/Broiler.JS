__reached = true; function f() { try { class C { [eval('if (0) super.x; "k"')]() {} } return 'ok'; } catch (e) { return e.name; } } f()
