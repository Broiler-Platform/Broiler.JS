class C { f = function () { return this === undefined; }; }
class D { constructor() {} f = function () { return this === undefined; }; }
var g = new C().f, h = new D().f;
print("3c-24-ctorless-instance-field-function => " + g() + ":" + h());
/* =>
3c-24-ctorless-instance-field-function => true:true
*/
