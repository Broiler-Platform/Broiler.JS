var h = (a) => { var a; return a; };
var k = ({ a }) => { var a; return a; };
print("3c-19-arrow-var-param-single-env => " + h(5) + ":" + k({ a: 6 }));
/* =>
3c-19-arrow-var-param-single-env => 5:6
*/
