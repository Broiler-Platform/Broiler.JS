// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. K7's second form: a parenthesised destructuring target with an anonymous default (no row; kept at 3f, R-3f-1).
var a8, t8;
[(a8) = function () {}] = [];
({ k: (t8) = function () {} } = {});
print("3f-07-k7-paren-destructuring => " + a8.name + "|" + t8.name);
