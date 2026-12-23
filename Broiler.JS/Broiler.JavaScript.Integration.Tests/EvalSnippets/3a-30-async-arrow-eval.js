var g = async (a) => { eval("var w = a"); return w + ":" + typeof w; };
g(4).then(function (v) { print("3a-30-async-arrow-eval => " + v); });
/* =>
3a-30-async-arrow-eval => 4:number
*/
