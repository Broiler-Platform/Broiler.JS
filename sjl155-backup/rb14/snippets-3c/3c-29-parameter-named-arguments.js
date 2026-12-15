// SJL-15.5 B-1 redo, commit 3c snippet 3c-29-parameter-named-arguments [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// a parameter named arguments with a parameter expression: the body var arguments is a binding of its own, seeded from the parameter
function f(arguments = 1, g = () => arguments) { var arguments; var s = arguments; arguments = 2; return [s, g(), arguments].join(); }
print("3c-29-parameter-named-arguments => " + f());
