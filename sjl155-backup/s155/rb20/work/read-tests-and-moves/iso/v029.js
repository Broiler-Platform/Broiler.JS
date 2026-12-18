print(String((0, eval)("function f() { { let g = 1; { function g() {} } } return typeof g; } f()")));
