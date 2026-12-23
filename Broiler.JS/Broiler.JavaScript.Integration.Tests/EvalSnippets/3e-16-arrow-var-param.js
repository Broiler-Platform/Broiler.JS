var h = (a) => { var a; return a; };
var k = ({ a }) => { var a; return a; };
var m = (a) => { function a() {} return typeof a; };
var n = (a) => { var a = a + 1; return a; };
print("3e-16-arrow-var-param => " + h(5) + ":" + k({ a: 6 }) + ":" + m(1) + ":" + n(7));
/* =>
3e-16-arrow-var-param => 5:6:function:8
*/
