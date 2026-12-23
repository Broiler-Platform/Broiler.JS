var o = { eval: eval, tag: 'o' };
function f() { with (o) { return (eval('this') === o) + ':' + (eval('this') === globalThis); } }
var p = { tag: 'p' };
function g() { with (p) { return typeof eval('this.tag'); } }
print("3b-16-with-eval-this-unchanged => " + (f() + ':' + g.call({ tag: 1 })));
/* =>
3b-16-with-eval-this-unchanged => false:true:number
*/
