// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// R-3c-1 (= rb14 3c-19): an arrow without parameter expressions has one environment (kept wrong at R3/3c)
var h = (a) => { var a; return a; };
var k = ({ a }) => { var a; return a; };
var m = (a) => { function a() {} return typeof a; };
print("td-01-arrow-var-param-single-env => " + h(5) + ":" + k({ a: 6 }) + ":" + m(1));
