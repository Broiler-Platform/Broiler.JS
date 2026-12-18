__reached = true; var e = 'outer'; function g() { var e = 'e'; eval(''); return (function () { return e; })(); } g()
