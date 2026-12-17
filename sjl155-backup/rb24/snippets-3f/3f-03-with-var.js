// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. A var declarator inside with, whose object holds the name: the store goes to the object (VisitVariableDeclaration L121-148).
var o3 = { f3: 1 };
with (o3) { var f3 = function () {}; }
print("3f-03-with-var => " + o3.f3.name + "|" + typeof f3);
