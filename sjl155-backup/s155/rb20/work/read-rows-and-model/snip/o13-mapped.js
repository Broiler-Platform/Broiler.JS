// [S] ArgumentsMapped: sloppy simple mapped; non-simple and strict unmapped
function m(a) { arguments[0] = 2; return a; }
function u(a, b = 1) { arguments[0] = 2; return a; }
function s(a) { "use strict"; arguments[0] = 2; return a; }
function w(a) { a = 3; return arguments[0]; }
print("o13 " + m(1) + " " + u(1) + " " + s(1) + " " + w(1));
