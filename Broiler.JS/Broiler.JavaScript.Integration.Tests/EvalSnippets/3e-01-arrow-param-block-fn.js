var g1 = (a) => { var b = a; { function a() {} } return b + "," + typeof a; };
var g2 = (a, c = 2) => { var b = a; { function a() {} } return b + "," + typeof a; };
print("3e-01-arrow-param-block-fn => " + g1(1) + ":" + g2(1));
/* =>
3e-01-arrow-param-block-fn => 1,number:1,number
*/
