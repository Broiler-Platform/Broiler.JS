// SJL-15.5 B-1 redo, commit 3c snippet 3c-25-ctorless-instance-field-arrow-store [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// an arrow in a constructor-less class's instance field: an assignment to an undeclared name throws (strict)
class C { f = () => { try { undeclared3c25 = 1; return "sloppy"; } catch (e) { return e.name; } }; }
var r = new C().f();
print("3c-25-ctorless-instance-field-arrow-store => " + r + ":" + typeof undeclared3c25);
