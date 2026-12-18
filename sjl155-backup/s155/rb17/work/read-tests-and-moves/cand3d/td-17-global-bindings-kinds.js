// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// DE2 at the Script: var/function become non-configurable global properties; let/const/class do not
var td17v = 1; function td17f() {} let td17l = 1; class td17c {}
var d = Object.getOwnPropertyDescriptor(globalThis, "td17v");
eval("var td17e = 1");
print("td-17-global-bindings-kinds => " + ("td17v" in globalThis) + "," + ("td17f" in globalThis) + "," + ("td17l" in globalThis) + "," + ("td17c" in globalThis) + "," + d.configurable + "," + delete td17e + "," + typeof td17e);
