// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF5 (scalar gate). A strict direct eval reads a local and arguments: the gate must not use the sloppy-only DirectEvalIn* facts.
function f(a) { "use strict"; var v = a; return eval("v + arguments.length"); }
print("3e-04-strict-eval-reads-local => " + f(1, 2));
