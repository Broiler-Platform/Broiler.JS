// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. A const C-style for head's declarator and a class assigned in a let head's update: the for-loop pass stores them through temporaries (design-3f 3.9 L6).
var r15a, r15b, r15c;
for (const f15 = function () {}; ;) { r15a = f15.name; break; }
for (const C15 = class { static n = this.name }; ;) { r15b = C15.name + '/' + C15.n; break; }
for (let D15, i15 = 0; i15 < 2; D15 = class {}, i15++) { if (i15 === 1) r15c = D15.name; }
print("3f-14-for-head-temps => " + r15a + "|" + r15b + "|" + r15c);
