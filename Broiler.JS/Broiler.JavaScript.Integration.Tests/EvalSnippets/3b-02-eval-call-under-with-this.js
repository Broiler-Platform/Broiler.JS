var o = { tag: 'fn', eval: function () { return (this === o) + ':' + (this && this.tag); } };
function f() { with (o) { return eval('x'); } }
print("3b-02-eval-call-under-with-this => " + (f()));
/* =>
3b-02-eval-call-under-with-this => true:fn
*/
