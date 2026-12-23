function row(id, fn) {
  var r;
  try { r = String(fn()); } catch (e) { r = 'THROWS ' + ((e && e.constructor && e.constructor.name) || typeof e); }
  print(id + ' => ' + r);
}
row('fk-declaration-simple', function () { function f(a) { arguments[0] = 9; var b = a; { function a() {} } return b + ',' + typeof a; } return f(1); });
row('fk-declaration-non-simple', function () { function f(a, c = 2) { arguments[0] = 9; var b = a; { function a() {} } return b + ',' + typeof a; } return f(1); });
row('fk-expression-named-simple', function () { var g = function f(a) { arguments[0] = 9; var b = a; { function a() {} } return b + ',' + typeof a; }; return g(1); });
row('fk-expression-destructured', function () { var g = function ({ a }) { arguments[0] = 9; var b = a; { function a() {} } return b + ',' + typeof a; }; return g({ a: 1 }); });
row('fk-arrow-simple', function () { var g = (a) => { var b = a; { function a() {} } return b + ',' + typeof a; }; return g(1); });
row('fk-arrow-non-simple', function () { var g = (a, c = 2) => { var b = a; { function a() {} } return b + ',' + typeof a; }; return g(1); });
row('fk-object-method-simple', function () { var o = { m(a) { arguments[0] = 9; var b = a; { function a() {} } return b + ',' + typeof a; } }; return o.m(1); });
row('fk-object-method-rest', function () { var o = { m(a, ...r) { arguments[0] = 9; var b = a; { function a() {} } return b + ',' + typeof a; } }; return o.m(1); });
row('fk-object-computed-method', function () { var k = 'm'; var o = { [k](a) { arguments[0] = 9; return a; } }; return o.m(1); });
row('fk-object-getter', function () { var o = { get g() { return typeof arguments + ',' + arguments.length; } }; return o.g; });
row('fk-object-setter-simple', function () { var out; var o = { set s(a) { arguments[0] = 9; out = a; } }; o.s = 1; return out; });
row('fk-object-setter-destructured', function () { var out; var o = { set s([a]) { arguments[0] = [9]; out = a; } }; o.s = [1]; return out; });
row('fk-object-generator-method', function () { var o = { *m(a, c = 2) { arguments[0] = 9; yield a; } }; return o.m(1).next().value; });
row('fk-object-async-method', function () { var out; var o = { async m(a) { arguments[0] = 9; out = a; } }; o.m(1); return out; });
row('fk-generator-declaration', function () { function* g(a) { arguments[0] = 9; yield a; } return g(1).next().value; });
row('fk-generator-expression-default', function () { var g = function* (a = 0) { arguments[0] = 9; yield a; }; return g(1).next().value; });
row('fk-async-declaration', function () { var out; async function f(a, c = 2) { arguments[0] = 9; out = a; } f(1); return out; });
row('fk-async-arrow', function () { var out; var f = async (a) => { var b = a; { function a() {} } out = b + ',' + typeof a; }; f(1); return out; });
row('fk-class-constructor', function () { class C { constructor(a) { arguments[0] = 9; this.v = a; } } return new C(1).v; });
row('fk-derived-constructor', function () { class B {} class C extends B { constructor(a, c = 2) { super(); arguments[0] = 9; this.v = a; } } return new C(1).v; });
row('fk-class-method', function () { class C { m(a) { arguments[0] = 9; var b = a; { function a() {} } return b + ',' + typeof a; } } return new C().m(1); });
row('fk-class-static-method', function () { class C { static m(a, ...r) { return a + ',' + r.length + ',' + arguments.length; } } return C.m(1, 2, 3); });
row('fk-class-accessors', function () { class C { get g() { return arguments.length; } set s(a) { this.v = a; } } var c = new C(); c.s = 4; return c.g + ',' + c.v; });
row('fk-class-generator-method', function () { class C { *m(a) { arguments[0] = 9; yield a; } } return new C().m(1).next().value; });
row('fk-class-field-arrow', function () { class C { f = (a, c = 2) => a + c; } return new C().f(1); });
row('fk-default-constructor-with-field', function () { class B { constructor(a) { this.a = a; } } class D extends B { f = 2; } var d = new D(1); return d.a + ',' + d.f; });
row('fk-nested-same-shape', function () { function f(a) { function f(a = 0) { arguments[0] = 9; return a; } arguments[0] = 9; return a + ',' + f(1); } return f(1); });
/* =>
fk-declaration-simple => 9,number|fk-declaration-non-simple => 1,number|fk-expression-named-simple => 9,number|fk-expression-destructured => 1,number|fk-arrow-simple => 1,number|fk-arrow-non-simple => 1,number|fk-object-method-simple => 9,number|fk-object-method-rest => 1,number|fk-object-computed-method => 9|fk-object-getter => object,0|fk-object-setter-simple => 9|fk-object-setter-destructured => 1|fk-object-generator-method => 1|fk-object-async-method => 9|fk-generator-declaration => 9|fk-generator-expression-default => 1|fk-async-declaration => 1|fk-async-arrow => 1,number|fk-class-constructor => 1|fk-derived-constructor => 1|fk-class-method => 1,number|fk-class-static-method => 1,2,3|fk-class-accessors => 0,4|fk-class-generator-method => 1|fk-class-field-arrow => 3|fk-default-constructor-with-field => 1,2|fk-nested-same-shape => 9,1
*/
