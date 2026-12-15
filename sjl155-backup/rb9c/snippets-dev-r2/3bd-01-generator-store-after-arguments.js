// SJL-15.5 B-1 redo, commit 3b development-only snippet 3bd-01-generator-store-after-arguments [S], written 2026-12-15 at RB-9c (paper), after c3b-dev1's runs were seen.
// DIAG (ruling (lxii), SI-1(b)): a sloppy generator whose direct eval under a with has an inherited-arguments plan and an
// argument that runs another direct eval (g's). The plan must be stored after the argument list, so g's eval takes no
// plan and reads g's own arguments. Edition: object. o3b (paper, RB-9 report 10.2): number. Dev-only; one line,
// "<id> => <value>", an exception as its constructor's name.
function row(id, fn) {
  var r;
  try { r = String(fn()); } catch (e) { r = 'THROWS ' + ((e && e.constructor && e.constructor.name) || typeof e); }
  print(id + ' => ' + r);
}
var seen; function g() { seen = eval('typeof arguments'); return '0'; }
function* f() { with ({ arguments: 1 }) { eval(g()); yield seen; } }
row('3bd-01-generator-store-after-arguments', function () { return f().next().value; });
