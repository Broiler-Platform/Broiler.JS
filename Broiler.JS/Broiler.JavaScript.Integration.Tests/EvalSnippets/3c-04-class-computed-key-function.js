class C { [(function () { return this === undefined ? "strictKey" : "sloppyKey"; })()]() { return 1; } }
print("3c-04-class-computed-key-function => " + Object.getOwnPropertyNames(C.prototype).filter(function (n) { return n !== "constructor"; }).join());
/* =>
3c-04-class-computed-key-function => strictKey
*/
