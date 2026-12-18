print(String((0, eval)("{ function g() { return 1; } } g()")));
print(String((0, eval)("'use strict'; { function g() {} } typeof g")));
print(String((0, eval)("function f() { { let g = 1; { function g() {} } } return typeof g; } f()")));
