// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF3 (ArgumentsMapped; forced strictness). A sloppy function's first arguments reference sits in a class heritage, compiled under forced strictness.
function f(a) { class C extends (arguments[0] = 9, Object) {} return a; }
print("3e-27-heritage-arguments-mapped => " + f(1));
