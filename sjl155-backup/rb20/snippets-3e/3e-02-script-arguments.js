// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF3 (R-3a-5, CI-7), 122a. A Script has no arguments binding: a top-level read is a Global reference.
var r = (() => typeof arguments)();
var s; try { s = String(arguments); } catch (e) { s = e.name; }
print("3e-02-script-arguments => " + r + "|" + typeof arguments + "|" + s);
