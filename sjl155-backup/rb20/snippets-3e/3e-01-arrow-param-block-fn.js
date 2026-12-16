// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): AB1 (K1 an arrow's parameter), 137a. A block function named like an arrow's parameter: no Annex B alias (B.3.2.1), so no body binding.
var g1 = (a) => { var b = a; { function a() {} } return b + "," + typeof a; };
var g2 = (a, c = 2) => { var b = a; { function a() {} } return b + "," + typeof a; };
print("3e-01-arrow-param-block-fn => " + g1(1) + ":" + g2(1));
