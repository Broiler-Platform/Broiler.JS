// SJL-15.5 B-1 redo, commit 3a snippet 3a-34-arrow-param-closure [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// K1's "arrow with non-simple parameters" and K14: a parameter closure of a holder arrow keeps the enclosing
// arguments; the body reads the created binding after the block.
function f() { var g = (a = () => typeof arguments) => { { function arguments() {} } return a() + "|" + typeof arguments; }; return g(); }
print("3a-34-arrow-param-closure => " + f());
