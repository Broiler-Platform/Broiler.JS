// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// a kept wrong answer at REF (V028-AB1, ab1/0005; test262 block-decl-func-skip-arguments), DIAG
function f() { { function arguments() {} } return typeof arguments; }
function g() { var before = typeof arguments; { function arguments() {} } return before; }
print("td-20-block-function-arguments => " + f() + "," + g());
