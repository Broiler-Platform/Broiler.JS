// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. Ordinary function code: a non-captured var and a parameter held as plain JSValue locals (scalar replacement), declarator and logical arms; '=' and a captured var as guards (design-3f 3.9 L4).
var r16a = (function () { var f16 = function () {}; var g16 = () => 1; var a16; a16 ??= function () {}; return [f16.name, g16.name, a16.name].join(); })();
var r16b = (function (b16) { b16 ||= () => 1; return b16.name; })(0);
var r16c = (function () { var e16; e16 = function () {}; return e16.name; })();
var r16d = (function () { var c16 = function () {}; return (function () { return c16.name; })(); })();
print("3f-15-function-locals => " + r16a + "|" + r16b + "|" + r16c + "|" + r16d);
