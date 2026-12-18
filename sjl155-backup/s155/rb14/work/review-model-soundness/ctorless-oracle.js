// review check: instance-field functions of a constructor-less class in sloppy Script code are strict (class code)
var out = [];
class C { f = function () { return this === undefined; }; g = () => { try { undeclaredRS = 1; return 'sloppy'; } catch (e) { return e.name; } }; }
var c = new C(); var f = c.f; out.push(f()); out.push(c.g());
class D { constructor() {} f = function () { return this === undefined; }; }
var d = new D(); var df = d.f; out.push(df());
console.log(out.join(':'));
