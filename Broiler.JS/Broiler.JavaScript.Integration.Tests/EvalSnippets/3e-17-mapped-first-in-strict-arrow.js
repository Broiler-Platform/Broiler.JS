function p(a) { var g = () => { "use strict"; return arguments; }; var o = g(); a = 9; return String(o[0]); }
print("3e-17-mapped-first-in-strict-arrow => " + p(1));
/* =>
3e-17-mapped-first-in-strict-arrow => 9
*/
