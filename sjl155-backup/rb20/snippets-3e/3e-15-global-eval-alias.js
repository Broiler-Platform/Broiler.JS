// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): AB1 (K1 later lexical; 3b-17's kin, 126a). A Script block function withheld by a later let, then a global direct eval declares it.
{ { function q() { return 1; } } let q; }
var t1 = typeof q;
eval("{ function q() { return 2; } }");
var t2; try { t2 = typeof q + ":" + q(); } catch (e) { t2 = e.name; }
print("3e-15-global-eval-alias => " + t1 + ":" + t2);
