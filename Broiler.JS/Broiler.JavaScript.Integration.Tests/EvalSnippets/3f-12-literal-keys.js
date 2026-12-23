var o13 = { 1e3: function () {}, 0x10: () => 1, .5: function () {} };
class C13 { 1e3 = function () {}; 1_0 = () => 1; 0x10n = function () {} }
var c13 = new C13();
print("3f-12-literal-keys => " + [o13[1000].name, o13[16].name, o13[0.5].name, c13[1000].name, c13[10].name, c13[16].name].join());
/* =>
3f-12-literal-keys => 1000,16,0.5,1000,10,16
*/
