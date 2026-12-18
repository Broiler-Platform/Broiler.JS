// RB-20 reader tests-and-moves, candidate DRAFT for commit 3e (paper; not a step input): R-3d-1: an arrow's body var or function of a parameter's name (one environment)
var h = (a) => { var a; return a; };
var k = ({ a }) => { var a; return a; };
var m = (a) => { function a() {} return typeof a; };
var n = (a) => { var a = a + 1; return a; };
print("c3e-16-arrow-var-param => " + h(5) + ":" + k({ a: 6 }) + ":" + m(1) + ":" + n(7));
