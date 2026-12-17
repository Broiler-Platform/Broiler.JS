// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. ??= to a with-object property and to an undeclared global property: AssignIdentifier's compound arm (L557-587).
var o4 = { a4: null };
with (o4) { a4 ??= function () {}; }
globalThis.u4 = null;
u4 ??= () => 1;
print("3f-04-dynamic-logical => " + o4.a4.name + "|" + u4.name);
