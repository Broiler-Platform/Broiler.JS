class C { f = () => { eval("var v3c26 = 1;"); return typeof v3c26; }; }
var r = new C().f();
print("3c-26-ctorless-instance-field-eval-var => " + r + ":" + typeof v3c26);
/* =>
3c-26-ctorless-instance-field-eval-var => undefined:undefined
*/
