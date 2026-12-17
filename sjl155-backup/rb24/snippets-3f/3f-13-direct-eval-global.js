// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. A direct eval at the Script's top level: var and ??= (vectors ne1/0019-0021's arm).
var r14 = eval('var f14 = function () {}; var a14; a14 ??= () => 1; f14.name + "|" + a14.name');
print("3f-13-direct-eval-global => " + r14);
