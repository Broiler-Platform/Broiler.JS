var r17a = (function () { eval('var f17 = function () {}'); return f17.name; })();
var r17b = (function () { var a17; eval('a17 ??= function () {}'); return a17.name; })();
print("3f-16-direct-eval-in-function => " + r17a + "|" + r17b);
/* =>
3f-16-direct-eval-in-function => f17|a17
*/
