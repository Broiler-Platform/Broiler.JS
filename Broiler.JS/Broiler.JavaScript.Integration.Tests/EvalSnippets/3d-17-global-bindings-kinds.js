var td17v = 1; function td17f() {} let td17l = 1; class td17c {}
var d = Object.getOwnPropertyDescriptor(globalThis, "td17v");
eval("var td17e = 1");
print("3d-17-global-bindings-kinds => " + ("td17v" in globalThis) + "," + ("td17f" in globalThis) + "," + ("td17l" in globalThis) + "," + ("td17c" in globalThis) + "," + d.configurable + "," + delete td17e + "," + typeof td17e);
/* =>
3d-17-global-bindings-kinds => true,true,false,false,false,true,undefined
*/
