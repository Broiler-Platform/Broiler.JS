// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): R-3d-1 (= R-3c-1), 137a. An arrow's body var or function of a parameter's name, single environment.
var h = (a) => { var a; return a; };
var k = ({ a }) => { var a; return a; };
var m = (a) => { function a() {} return typeof a; };
var n = (a) => { var a = a + 1; return a; };
print("3e-16-arrow-var-param => " + h(5) + ":" + k({ a: 6 }) + ":" + m(1) + ":" + n(7));
