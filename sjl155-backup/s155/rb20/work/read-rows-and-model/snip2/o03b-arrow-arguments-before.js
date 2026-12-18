// [S] o03 variant: strict-free arrow, arguments before the block, with no block function (control)
function f() { return (() => typeof arguments)(); }
function h() { return (() => { var r0 = typeof arguments; { let z; } return r0; })(); }
print("o03b " + f(1) + " " + h(1));
