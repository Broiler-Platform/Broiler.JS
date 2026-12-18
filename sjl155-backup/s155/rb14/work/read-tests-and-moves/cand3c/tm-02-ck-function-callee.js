// FF1, class code: arguments.callee in a function written in a class's computed key throws (strict arguments object).
var r;
class C { [(function () { try { r = typeof arguments.callee; } catch (e) { r = e.name; } return 'm'; })()]() {} }
print(r);
