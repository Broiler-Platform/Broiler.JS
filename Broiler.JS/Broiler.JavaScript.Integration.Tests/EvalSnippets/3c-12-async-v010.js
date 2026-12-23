async function f(a, b = function () { return a; }) { var a = 2; await null; return a + "," + b(); }
var h = async (a, b = () => a) => { var a = 3; return a + "," + b(); };
f(1).then(function (v) { return h(1).then(function (w) { print("3c-12-async-v010 => " + v + "|" + w); }); });
/* =>
3c-12-async-v010 => 2,1|3,1
*/
