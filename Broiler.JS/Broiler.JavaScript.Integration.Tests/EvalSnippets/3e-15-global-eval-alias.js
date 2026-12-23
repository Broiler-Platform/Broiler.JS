{ { function q() { return 1; } } let q; }
var t1 = typeof q;
eval("{ function q() { return 2; } }");
var t2; try { t2 = typeof q + ":" + q(); } catch (e) { t2 = e.name; }
print("3e-15-global-eval-alias => " + t1 + ":" + t2);
/* =>
3e-15-global-eval-alias => undefined:function:2
*/
