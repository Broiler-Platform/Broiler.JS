// SJL-15.5 B-1 redo, snippet for commits 1 and 2 (written 2026-12-11, stage RB-1b, paper; answers 94a and 95a): a block
// function named arguments (K14's family, "no row; expected no move", the predeclared list's section 7), run as a Script
// rather than as eval code, at the three readers commit 2 changes (design-2.md 2.3 and 6.1). Written from the merged words
// alone; only forms where node 22 gives the edition's answer (an arrow is read after its block only).
// Run as a Script by `--script-host`; one line per row, "<id> => <value>", an exception as its constructor's name.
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
