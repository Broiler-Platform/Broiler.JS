// SJL-15.5 B-1 redo, commit 3c snippet 3c-17-nonsimple-noexpr-control [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// control: patterns and rest without expressions keep one environment (the model's FF4 false; the proxy would say separate)
function f([a], ...r) { var a; var r; return a + "," + r.length; }
var g = function ({ p }) { function p() {} return typeof p; };
print("3c-17-nonsimple-noexpr-control => " + f([3], 1, 2) + "|" + g({ p: 1 }));
