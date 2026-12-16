// SJL-15.5 B-1 redo, commit 3d snippet 3d-20-block-function-arguments [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// a block function named arguments (a kept wrong answer: V028-AB1, ab1/0005, test262 block-decl-func-skip-arguments)
function f() { { function arguments() {} } return typeof arguments; }
function g() { var before = typeof arguments; { function arguments() {} } return before; }
print("3d-20-block-function-arguments => " + f() + "," + g());
