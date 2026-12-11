// SJL-15.5 B-1 redo, commit 3b snippet 3b-12-with-closure-reads-with-object [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// With control (Issue921's closure guard): a closure made in a with reads the with object's binding.
function m(x) { with ({ x: 9000 }) return function (y) { return x + y; }; }
print("3b-12-with-closure-reads-with-object => " + (m(3)(10)));
