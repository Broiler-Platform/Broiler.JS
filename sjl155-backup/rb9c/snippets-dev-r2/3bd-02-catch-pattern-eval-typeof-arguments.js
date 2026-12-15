// SJL-15.5 B-1 redo, commit 3b development-only snippet 3bd-02-catch-pattern-eval-typeof-arguments [S], written 2026-12-15 at RB-9c (paper), after c3b-dev1's runs were seen.
// DIAG (ruling (lxiii), SI-8 route 1): a direct eval in a catch parameter's pattern default, which f's eval detector
// misses, under a with in f: f's arguments binding must exist for the plan's last step. Edition: object. o3b (paper,
// RB-9b 5.1): ReferenceError. Dev-only; one line, "<id> => <value>", an exception as its constructor's name.
function row(id, fn) {
  var r;
  try { r = String(fn()); } catch (e) { r = 'THROWS ' + ((e && e.constructor && e.constructor.name) || typeof e); }
  print(id + ' => ' + r);
}
function f() { with ({}) { try { throw {}; } catch ({ a = eval('typeof arguments') }) { return a; } } }
row('3bd-02-catch-pattern-eval-typeof-arguments', f);
