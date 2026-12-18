// FF1, class code: a function written in a class's computed key in sloppy Script code is strict (class code).
class C { [(function () { return 'k' + String(this === undefined); })()]() {} }
print(Object.getOwnPropertyNames(C.prototype).join());
