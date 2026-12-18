__reached = true; function f() { let arguments = 1; { function arguments() {} } return typeof arguments; } f()
