var h = (a) => { var a; return a; };
var k = ({ a }) => { var a; return a; };
var m = (a) => { function a() {} return typeof a; };
print("3d-01-arrow-var-param-single-env => " + h(5) + ":" + k({ a: 6 }) + ":" + m(1));
/* =>
3d-01-arrow-var-param-single-env => 5:6:function
*/
