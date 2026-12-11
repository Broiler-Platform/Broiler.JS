// SJL-15.5 B-1 redo, commit 3b snippet c3b3-08-var-update-control [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Static control (test262's existing-var-update shape): a Script var f makes the model's answer Static.
var f;
{ function f() { return 1; } }
eval('{ function f() { return 2; } }');
print("c3b3-08-var-update-control => " + (typeof f + ':' + f() + ':' + globalThis.f()));
