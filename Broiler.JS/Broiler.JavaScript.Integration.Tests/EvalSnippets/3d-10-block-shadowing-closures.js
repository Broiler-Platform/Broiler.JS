let x = "o"; var f;
{ let x = "i"; f = function () { return x; }; }
var g; { const x = "c"; { let x = "n"; g = () => x; } }
print("3d-10-block-shadowing-closures => " + x + "," + f() + "," + g());
/* =>
3d-10-block-shadowing-closures => o,i,n
*/
