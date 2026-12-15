// SJL-15.5 B-1 redo, commit 3c snippet 3c-19-arrow-var-param-single-env [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// R-3c-1 (kept): an arrow without parameter expressions has one environment; R3 gives its body a fresh binding
var h = (a) => { var a; return a; };
var k = ({ a }) => { var a; return a; };
print("3c-19-arrow-var-param-single-env => " + h(5) + ":" + k({ a: 6 }));
