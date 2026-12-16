// SJL-15.5 B-1 redo, commit 3d snippet 3d-01-arrow-var-param-single-env [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// an arrow without parameter expressions whose body declares a var or a function of a parameter name (R-3c-1)
var h = (a) => { var a; return a; };
var k = ({ a }) => { var a; return a; };
var m = (a) => { function a() {} return typeof a; };
print("3d-01-arrow-var-param-single-env => " + h(5) + ":" + k({ a: 6 }) + ":" + m(1));
