function t(id, fn) { var r; try { r = String(fn()); } catch (e) { r = "THROWS " + e.name; } console.log(id + " => " + r); }
t("M7-paren-operands", function () { var o = { p: 1 }; globalThis.gq7 = 1; return typeof (undeclared7) + "|" + delete (gq7) + "|" + (o.p, delete (o.p)) + "|" + -(5) + "|" + typeof -(5n); });
