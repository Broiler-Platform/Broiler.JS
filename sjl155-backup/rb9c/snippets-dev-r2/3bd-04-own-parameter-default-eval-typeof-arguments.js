// SJL-15.5 B-1 redo, commit 3b development-only snippet 3bd-04-own-parameter-default-eval-typeof-arguments [S], written 2026-12-15 at RB-9c (paper), after c3b-dev1's runs were seen.
// DIAG (ruling (lxiii), SI-8 route 3): a direct eval under a with in an arrow in f's own parameter default, compiled
// before f makes its arguments binding (CreateFunction L354-393 before L419-422). Edition: object. o3b (paper, RB-9b
// review): ReferenceError. Dev-only; one line, "<id> => <value>", an exception as its constructor's name.
function row(id, fn) {
  var r;
  try { r = String(fn()); } catch (e) { r = 'THROWS ' + ((e && e.constructor && e.constructor.name) || typeof e); }
  print(id + ' => ' + r);
}
function f(a = () => { with ({}) return eval('typeof arguments'); }) { return a(); }
row('3bd-04-own-parameter-default-eval-typeof-arguments', f);
