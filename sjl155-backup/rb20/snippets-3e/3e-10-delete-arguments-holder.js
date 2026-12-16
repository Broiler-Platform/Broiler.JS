// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): CI-11. delete arguments in arrows at program scope with a direct eval.
var r = (() => { eval(""); return delete arguments; })();
var s = (() => { eval("var arguments = 1"); return delete arguments; })();
print("3e-10-delete-arguments-holder => " + r + ":" + s);
