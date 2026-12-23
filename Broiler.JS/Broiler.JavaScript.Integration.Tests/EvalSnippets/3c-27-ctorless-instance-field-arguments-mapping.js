class C { f = function (a) { arguments[0] = 9; return a; }; }
print("3c-27-ctorless-instance-field-arguments-mapping => " + new C().f(1));
/* =>
3c-27-ctorless-instance-field-arguments-mapping => 1
*/
