// read-code-sites oracle probe 4: the fk-arrow rows' shapes and an arrow block function named like a parameter.
var out = [];
out.push("fk-arrow-simple " + ((a) => { var b = a; { function a() {} } return b + ',' + typeof a; })(1));
out.push("fk-arrow-non-simple " + ((a, c = 2) => { var b = a; { function a() {} } return b + ',' + typeof a; })(1));
var o4; (async (a) => { var b = a; { function a() {} } o4 = b + ',' + typeof a; })(1);
out.push("fk-async-arrow " + o4);
out.push("arrow-param-arguments " + (function f() { var g = (arguments) => { { function arguments() {} } return eval("typeof arguments"); }; return g(5); })());
console.log(out.join("\n"));
