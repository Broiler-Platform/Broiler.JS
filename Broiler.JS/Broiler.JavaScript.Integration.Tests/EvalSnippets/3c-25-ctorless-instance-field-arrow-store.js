class C { f = () => { try { undeclared3c25 = 1; return "sloppy"; } catch (e) { return e.name; } }; }
var r = new C().f();
print("3c-25-ctorless-instance-field-arrow-store => " + r + ":" + typeof undeclared3c25);
/* =>
3c-25-ctorless-instance-field-arrow-store => ReferenceError:undefined
*/
