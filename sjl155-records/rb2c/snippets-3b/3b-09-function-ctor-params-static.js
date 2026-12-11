// SJL-15.5 B-1 redo, commit 3b snippet 3b-09-function-ctor-params-static [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Static-parameter control (RB-2c review): the Function constructor compiles a whole function expression with no
// argsList, so a and undefined are real parameters (Static answers; undefined is not folded); not IsHostArgumentName's reach.
var h = new Function('a', 'undefined', 'return a + ":" + typeof undefined;');
print("3b-09-function-ctor-params-static => " + (h(1, 2)));
