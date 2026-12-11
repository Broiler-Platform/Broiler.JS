// SJL-15.5 B-1 redo, commit 3b snippet 3b-02-eval-call-under-with-this [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// Role of the lost D1 snippet 3b-02 (recorded 'true:fn' at 3b): eval(...) whose callee the with object supplies is an
// ordinary call with the with object as this (EvaluateCall: WithBaseObject); the shape is this stage's.
var o = { tag: 'fn', eval: function () { return (this === o) + ':' + (this && this.tag); } };
function f() { with (o) { return eval('x'); } }
print("3b-02-eval-call-under-with-this => " + (f()));
