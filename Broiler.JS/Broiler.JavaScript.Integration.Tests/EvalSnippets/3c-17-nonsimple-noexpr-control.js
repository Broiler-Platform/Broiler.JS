function f([a], ...r) { var a; var r; return a + "," + r.length; }
var g = function ({ p }) { function p() {} return typeof p; };
print("3c-17-nonsimple-noexpr-control => " + f([3], 1, 2) + "|" + g({ p: 1 }));
/* =>
3c-17-nonsimple-noexpr-control => 3,2|function
*/
