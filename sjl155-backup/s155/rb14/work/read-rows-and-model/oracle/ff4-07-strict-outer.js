'use strict';
function f(a, b = () => a) { var a = 2; return a + ',' + b(); }
print(f(1));
