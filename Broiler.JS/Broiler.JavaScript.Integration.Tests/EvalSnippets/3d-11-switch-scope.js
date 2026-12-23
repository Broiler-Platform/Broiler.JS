var r = [];
switch (2) { case 1: let a = 1; case 2: function sf() { return typeof a; } r.push(typeof sf); }
var after = typeof sf;
try { r.push(sf()); } catch (e) { r.push(e.name); }
print("3d-11-switch-scope => " + r.join(",") + "," + after);
/* =>
3d-11-switch-scope => function,ReferenceError,function
*/
