var r = [];
if (true) function ic() { return 1; }
r.push(ic());
if (false) ; else function ie() { return 2; }
r.push(ie());
lbl: function lf() { return 3; }
r.push(lf());
print("3d-19-if-clause-and-labelled-functions => " + r.join(","));
/* =>
3d-19-if-clause-and-labelled-functions => 1,2,3
*/
