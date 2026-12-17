// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. Indirect-eval global code: var declarators of an anonymous function, arrow, async function and generator (V039's arm).
var r = (0, eval)("var f1 = function () {}; var g1 = () => 1; var h1 = async function () {}; var i1 = function* () {}; [f1.name, g1.name, h1.name, i1.name].join()");
print("3f-01-indirect-var-kinds => " + r);
