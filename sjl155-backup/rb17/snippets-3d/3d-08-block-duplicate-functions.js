// SJL-15.5 B-1 redo, commit 3d snippet 3d-08-block-duplicate-functions [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a sloppy block declaring one function twice (B.3.2): the last initialises the block binding
var r;
{ function bd() { return 1; } function bd() { return 2; } r = bd(); }
print("3d-08-block-duplicate-functions => " + r + "," + bd());
