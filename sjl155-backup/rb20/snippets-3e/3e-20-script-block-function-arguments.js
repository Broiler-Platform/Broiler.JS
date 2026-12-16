// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): CI-12, AB1. A Script-level block function named arguments: the Script alias, read at top level and in an arrow.
{ function arguments() { return "fa"; } }
var r = (() => typeof arguments)();
print("3e-20-script-block-function-arguments => " + typeof arguments + "|" + r + "|" + arguments());
