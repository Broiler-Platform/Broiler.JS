var t1 = typeof td07f;
function td07f() { return 1; }
function td07f() { return 2; }
var td07v = td07g; var td07g = 0; function td07g() {}
function inner() { var s = typeof q; function q() { return "a"; } var q; function q() { return "b"; } return s + ":" + q(); }
print("3d-07-duplicate-functions-last-wins => " + t1 + "," + td07f() + "," + typeof td07v + "," + typeof td07g + "," + inner());
/* =>
3d-07-duplicate-functions-last-wins => function,2,function,number,function:b
*/
