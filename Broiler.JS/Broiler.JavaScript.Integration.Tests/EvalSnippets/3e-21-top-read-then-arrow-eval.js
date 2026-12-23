var t = typeof arguments;
var r = (() => { eval("var arguments = 1"); return typeof arguments; })();
print("3e-21-top-read-then-arrow-eval => " + t + "|" + r);
/* =>
3e-21-top-read-then-arrow-eval => undefined|number
*/
