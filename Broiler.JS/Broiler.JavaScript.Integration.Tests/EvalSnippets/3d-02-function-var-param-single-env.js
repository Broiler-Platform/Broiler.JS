function f(a) { var a; return a; }
function g({ a }) { var a; return a; }
function r(...a) { var a; return a.length; }
var o = { m([a]) { var a; return a; }, set s(v) { var v; this.w = v; } };
o.s = 8;
class C { constructor({ p }) { var p; this.p = p; } }
print("3d-02-function-var-param-single-env => " + [f(1), g({ a: 2 }), r(1, 2, 3), o.m([4]), o.w, new C({ p: 9 }).p].join(","));
/* =>
3d-02-function-var-param-single-env => 1,2,3,4,8,9
*/
