__reached = true; function f() { var local = 1; return Function('return typeof local;')(); } f()
