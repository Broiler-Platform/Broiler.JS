// FF1, class code: a function in the heritage expression is strict (R3 sets IsStrictMode there; control for tm-01).
var seen;
class C extends (function () { seen = this === undefined; return Object; })() {}
print(String(seen));
