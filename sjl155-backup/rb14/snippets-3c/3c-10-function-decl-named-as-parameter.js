// SJL-15.5 B-1 redo, commit 3c snippet 3c-10-function-decl-named-as-parameter [S], written 2026-12-15 at RB-14 (paper), a DRAFT step input:
// not in s155/b1/inputs; a v13 list change only by an owner answer (design-3c.md 7, Q-155-100).
// a body function declaration of a parameter's name sets the body binding; parameter closures keep the parameter
function f(a, b = () => a) { function a() {} return typeof a + "," + typeof b(); }
print("3c-10-function-decl-named-as-parameter => " + f(1));
