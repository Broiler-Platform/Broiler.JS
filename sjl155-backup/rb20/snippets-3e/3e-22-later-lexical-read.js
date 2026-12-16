// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): AB1 (K1 a later lexical declaration). A later let in an enclosing block withholds the alias; read directly at function level.
function f() { { { function g() {} } let g; } try { return String(g); } catch (e) { return e.name; } }
print("3e-22-later-lexical-read => " + f());
