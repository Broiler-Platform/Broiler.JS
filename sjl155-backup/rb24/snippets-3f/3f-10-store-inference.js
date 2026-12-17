// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. Stores outside every named-evaluation site that o3e's binding setter may name (the model says nothing; 3f adds no clear).
var r11; try { throw function () {}; } catch (e) { r11 = e.name; }
var arr11 = [function () {}]; var a11; a11 ??= arr11[0];
var v11; for (v11 of [function () {}]);
print("3f-10-store-inference => " + r11 + "|" + a11.name + "|" + v11.name);
