// SJL-15.5 B-1 redo, commit 3c snippet 3c-01-paren-directive-functions [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// a parenthesised "use strict" is no directive, and a later directive after it is outside the prologue
function f() { ("use strict"); return this === undefined; }
function g() { ("x"); "use strict"; return this === undefined; }
print("3c-01-paren-directive-functions => " + f() + ":" + g());
