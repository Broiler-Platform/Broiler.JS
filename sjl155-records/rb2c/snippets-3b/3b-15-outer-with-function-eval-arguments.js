// SJL-15.5 B-1 redo, commit 3b snippet 3b-15-outer-with-function-eval-arguments [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Control of the M3/M7 gate: the with lies outside the function that owns arguments, so eval code's arguments is that
// function's arguments object, never the outer with object's property.
var o = { arguments: 1 };
with (o) { var f = function () { return typeof eval('arguments'); }; }
function g() { with (o) { return (function () { return typeof eval('arguments'); })(); } }
print("3b-15-outer-with-function-eval-arguments => " + (f() + ':' + g()));
