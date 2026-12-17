// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. Object-literal values, methods, computed and symbol keys, __proto__ forms, class fields and accessors: gate from the model, name as today.
var s12 = Symbol('d');
var o12 = { m: function () {}, n() {}, ['x' + 1]: () => 1, [s12]: function () {}, get g() { return 1; } };
var p12 = Object.getPrototypeOf({ __proto__: function () {} });
var q12 = Object.getOwnPropertyDescriptor({ ['__proto__']: function () {} }, '__proto__').value;
class C12 { static #m = function () {}; f = () => 1; __proto__ = function () {}; static pm() { return C12.#m.name; } }
var c12 = new C12();
print("3f-11-object-and-fields => " + [o12.m.name, o12.n.name, o12.x1.name, o12[s12].name, Object.getOwnPropertyDescriptor(o12, "g").get.name, p12.name, q12.name, C12.pm(), c12.f.name, c12.__proto__.name].join());
