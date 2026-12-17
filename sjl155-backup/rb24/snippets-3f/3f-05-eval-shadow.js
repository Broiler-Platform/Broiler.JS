// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. = and ??= of a function to an outer name from a function with a direct eval in its parameters (ShadowAssign).
var h5, h6;
(function (p = eval('1')) { h5 = function () {}; h6 ??= function () {}; })();
print("3f-05-eval-shadow => " + h5.name + "|" + h6.name);
