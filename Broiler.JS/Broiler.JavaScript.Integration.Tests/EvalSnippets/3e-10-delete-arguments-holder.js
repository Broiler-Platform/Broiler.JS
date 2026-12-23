var r = (() => { eval(""); return delete arguments; })();
var s = (() => { eval("var arguments = 1"); return delete arguments; })();
print("3e-10-delete-arguments-holder => " + r + ":" + s);
/* =>
3e-10-delete-arguments-holder => true:true
*/
