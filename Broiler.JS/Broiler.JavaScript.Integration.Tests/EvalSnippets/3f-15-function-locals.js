var r16a = (function () { var f16 = function () {}; var g16 = () => 1; var a16; a16 ??= function () {}; return [f16.name, g16.name, a16.name].join(); })();
var r16b = (function (b16) { b16 ||= () => 1; return b16.name; })(0);
var r16c = (function () { var e16; e16 = function () {}; return e16.name; })();
var r16d = (function () { var c16 = function () {}; return (function () { return c16.name; })(); })();
print("3f-15-function-locals => " + r16a + "|" + r16b + "|" + r16c + "|" + r16d);
/* =>
3f-15-function-locals => f16,g16,a16|b16|e16|c16
*/
