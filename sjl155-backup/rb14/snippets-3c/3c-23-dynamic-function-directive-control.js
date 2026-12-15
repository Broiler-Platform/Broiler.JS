// SJL-15.5 B-1 redo, commit 3c snippet 3c-23-dynamic-function-directive-control [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// control: the Function constructor's body directive; a directive with non-simple parameters is an early error
var r1 = new Function("'use strict'; return this === undefined;")();
var r2 = new Function("return this === undefined;")();
var r3; try { new Function("a = 1", "'use strict';"); r3 = "ok"; } catch (e) { r3 = e.name; }
print("3c-23-dynamic-function-directive-control => " + r1 + "," + r2 + "," + r3);
