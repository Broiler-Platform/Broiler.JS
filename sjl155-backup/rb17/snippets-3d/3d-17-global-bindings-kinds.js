// SJL-15.5 B-1 redo, commit 3d snippet 3d-17-global-bindings-kinds [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// var and function become non-configurable global properties; let and class do not; an eval var is deletable
var td17v = 1; function td17f() {} let td17l = 1; class td17c {}
var d = Object.getOwnPropertyDescriptor(globalThis, "td17v");
eval("var td17e = 1");
print("3d-17-global-bindings-kinds => " + ("td17v" in globalThis) + "," + ("td17f" in globalThis) + "," + ("td17l" in globalThis) + "," + ("td17c" in globalThis) + "," + d.configurable + "," + delete td17e + "," + typeof td17e);
