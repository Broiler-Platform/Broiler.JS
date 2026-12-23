function* g(a, b = function () { return a; }) { var a = 2; yield a + "," + b(); }
print("3c-11-generator-v010 => " + g(1).next().value);
/* =>
3c-11-generator-v010 => 2,1
*/
