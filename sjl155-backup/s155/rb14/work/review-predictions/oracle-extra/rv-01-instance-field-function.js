// reviewer oracle only (not a step input): an instance field function of a constructor-less class is class code, strict
class C { f = function () { return this === undefined; }; }
var g = new C().f;
class D { constructor() {} f = function () { return this === undefined; }; }
var h = new D().f;
print("rv-01-instance-field-function => " + g() + ":" + h());
