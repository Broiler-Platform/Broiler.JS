// SJL-15.5 B-1 redo, commit 3c snippet 3c-02-paren-directive-script [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// the Script-level form: a parenthesised "use strict" leaves the Script sloppy
("use strict");
var r;
try { undeclared3c02 = 1; r = "sloppy"; } catch (e) { r = e.name; }
print("3c-02-paren-directive-script => " + r);
