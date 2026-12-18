// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// DE1: a sloppy block may declare one function twice (B.3.2); the last initialises the block binding
var r;
{ function bd() { return 1; } function bd() { return 2; } r = bd(); }
print("td-08-block-duplicate-functions => " + r + "," + bd());
