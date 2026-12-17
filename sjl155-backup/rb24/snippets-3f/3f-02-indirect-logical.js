// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. Indirect-eval global code: ||=, &&= and ??= of a function, an arrow and a class to a root var (V041's arm).
var r = (0, eval)("var b1 = 0; b1 ||= function () {}; var c1 = 1; c1 &&= () => 1; var d1; d1 ??= class {}; [b1.name, c1.name, d1.name].join()");
print("3f-02-indirect-logical => " + r);
