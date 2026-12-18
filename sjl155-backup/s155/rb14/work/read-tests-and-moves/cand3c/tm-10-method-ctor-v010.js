// FF4 x method kinds: the V010 shape in an object method, a class method, a class constructor and a setter.
var o = { m(a, b = () => a) { var a = 2; return a + ',' + b(); }, set s(v = () => 0) { var v = 4; this.w = String(v); } };
class C { constructor(a, b = () => a) { var a = 5; this.r = a + ',' + b(); } k(a, b = () => a) { var a = 6; return a + ',' + b(); } }
o.s = undefined;
print(o.m(1) + '|' + new C(1).r + '|' + new C(0).k(1) + '|' + o.w);
