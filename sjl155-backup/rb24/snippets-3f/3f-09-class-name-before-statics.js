// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. An anonymous class whose static field reads this.name, at an assignment, an object value, a computed key and a declarator (R-3f-2).
var C10; C10 = class { static n = this.name };
var o10 = { k: class { static n = this.name }, ['k' + 1]: class { static n = this.name } };
var D10 = class { static n = this.name };
print("3f-09-class-name-before-statics => " + C10.n + "|" + o10.k.n + "|" + o10.k1.n + "|" + D10.n);
