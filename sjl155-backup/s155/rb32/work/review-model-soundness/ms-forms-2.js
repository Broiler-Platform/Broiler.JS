function t(id, fn) { var r; try { r = String(fn()); } catch (e) { r = "THROWS " + e.name; } console.log(id + " => " + r); }
t("M5-paren-anon-value-named", function () { var f; f = (function () {}); var h; h ||= ((() => 1)); var o = { a: (function () {}), [("k")]: (class {}) }; return f.name + "|" + h.name + "|" + o.a.name + "|" + o.k.name; });
t("M6-this-typeof-arg", function () { function g(x) { return typeof x; } return (function () { "use strict"; return typeof this + "|" + g(this); })(); });
