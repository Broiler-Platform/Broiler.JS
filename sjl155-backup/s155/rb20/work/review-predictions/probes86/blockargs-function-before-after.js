__reached = true; function f() { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } f()
