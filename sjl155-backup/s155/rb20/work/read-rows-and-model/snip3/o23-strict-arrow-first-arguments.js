// [S] FF3 ArgumentsMapped is the function's: a sloppy f whose first arguments reference is in a strict arrow
function f(a) { return (() => { "use strict"; arguments[0] = 2; return a; })(); }
function g(a) { var h = () => { "use strict"; return arguments; }; var o = h(); o[0] = 3; return a; }
print("o23 " + f(1) + " " + g(1));
