function f() { var x = "fi"; class C { y = eval("x"); } return new C().y; }
var r; try { r = f(); } catch (e) { r = e.name; }
print("3e-26-class-field-eval-reads-local => " + r);
/* =>
3e-26-class-field-eval-reads-local => fi
*/
