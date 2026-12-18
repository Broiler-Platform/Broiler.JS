__reached = true; function f(a = 1) { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } f()
