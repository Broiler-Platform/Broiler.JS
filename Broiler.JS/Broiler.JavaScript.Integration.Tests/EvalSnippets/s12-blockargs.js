function row(id, fn) {
  var r;
  try { r = String(fn()); } catch (e) { r = 'THROWS ' + ((e && e.constructor && e.constructor.name) || typeof e); }
  print(id + ' => ' + r);
}
row('ba-function', function () { function f() { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } return f(); });
row('ba-function-non-simple', function () { function f(a = 1) { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } return f(); });
row('ba-function-call-after', function () { function f() { { function arguments() { return 'copied'; } } return arguments(); } return f(); });
row('ba-arrow-non-simple-after', function () { function outer() { var g = (a = 1) => { { function arguments() { return 'fn'; } } return typeof arguments + '|' + arguments(); }; return g(); } return outer(); });
row('ba-arrow-simple-after', function () { function outer() { var g = (a) => { { function arguments() { return 'fn'; } } return typeof arguments + '|' + arguments(); }; return g(1); } return outer(); });
row('ba-parameter-named-arguments', function () { function f(arguments) { { function arguments() {} } return typeof arguments; } return f(3); });
row('ba-default-parameter-named-arguments', function () { function f(arguments = 2) { { function arguments() {} } return typeof arguments; } return f(); });
row('ba-let-blocks-copy-out', function () { function f() { let arguments = 1; { function arguments() {} } return typeof arguments; } return f(); });
row('ba-method', function () { var o = { m() { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; } }; return o.m(); });
row('ba-generator', function () { function* g() { var before = typeof arguments; { function arguments() {} } yield before + '|' + typeof arguments; } return g().next().value; });
/* =>
ba-function => object|function|ba-function-non-simple => object|function|ba-function-call-after => copied|ba-arrow-non-simple-after => function|fn|ba-arrow-simple-after => function|fn|ba-parameter-named-arguments => number|ba-default-parameter-named-arguments => number|ba-let-blocks-copy-out => number|ba-method => object|function|ba-generator => object|function
*/
