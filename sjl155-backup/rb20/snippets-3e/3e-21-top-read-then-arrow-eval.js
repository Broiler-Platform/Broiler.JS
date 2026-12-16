// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF3 (R-3a-8, CI-10). A top-level read, then a program-scope arrow whose eval declares var arguments.
var t = typeof arguments;
var r = (() => { eval("var arguments = 1"); return typeof arguments; })();
print("3e-21-top-read-then-arrow-eval => " + t + "|" + r);
