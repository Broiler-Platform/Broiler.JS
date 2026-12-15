// SJL-15.5 B-1 redo, commit 3c snippet 3c-07-directive-controls [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// controls: a directive; a directive after a plain string; an escaped one (no directive); a function in the heritage
function a() { "use strict"; return this === undefined; }
function b() { "x"; "use strict"; return this === undefined; }
function c() { 'use\x20strict'; return this === undefined; }
var h;
class D extends (function () { h = this === undefined; return Object; })() {}
print("3c-07-directive-controls => " + a() + ":" + b() + ":" + c() + ":" + h);
