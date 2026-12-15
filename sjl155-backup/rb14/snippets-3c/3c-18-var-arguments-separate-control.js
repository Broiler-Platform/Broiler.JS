// SJL-15.5 B-1 redo, commit 3c snippet 3c-18-var-arguments-separate-control [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// control: a body var arguments under parameter expressions is seeded from the arguments object (VisitBlock L98's branch)
function f(a = 0, g = () => arguments) { var arguments; return typeof arguments + "," + (g() === arguments); }
print("3c-18-var-arguments-separate-control => " + f());
