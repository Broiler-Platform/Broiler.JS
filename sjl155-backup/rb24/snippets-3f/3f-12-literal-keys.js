// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. Numeric and BigInt literal keys of object values and class fields: 3f keeps the compiler's own key strings (R-3f-3).
var o13 = { 1e3: function () {}, 0x10: () => 1, .5: function () {} };
class C13 { 1e3 = function () {}; 1_0 = () => 1; 0x10n = function () {} }
var c13 = new C13();
print("3f-12-literal-keys => " + [o13[1000].name, o13[16].name, o13[0.5].name, c13[1000].name, c13[10].name, c13[16].name].join());
