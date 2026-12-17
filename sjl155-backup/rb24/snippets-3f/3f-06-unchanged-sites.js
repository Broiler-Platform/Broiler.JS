// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. Forms whose answers 3f keeps: a parenthesised ??= target, a let in indirect-eval code, a plain = to a root var, a named function, a comma.
var r = (0, eval)("var a7; (a7) ??= function () {}; let l7 = function () {}; var e7; e7 = function () {}; var z7 = function w7() {}; var y7 = (0, function () {}); [a7.name, l7.name, e7.name, z7.name, y7.name].join()");
print("3f-06-unchanged-sites => " + r);
