// RB-32 model-soundness reviewer: spec answers (node) at forms where a port that reads library fields could differ from o3g.
function t(id, fn) { var r; try { r = String(fn()); } catch (e) { r = "THROWS " + e.name; } console.log(id + " => " + r); }
// M1 raw of a piece whose text begins with "}" (o3g strips every leading "}" from the token text)
t("M1-raw-leading-brace-first", function () { return JSON.stringify(String.raw`}a`); });
t("M1b-raw-leading-brace-tail", function () { return JSON.stringify(String.raw`${0}}b`); });
t("M1c-raw-leading-braces-middle", function () { return JSON.stringify(String.raw`${0}}}c${1}d`); });
// M2 two tagged-template sites starting at one offset (o3g keys the strings object by the tag's first token)
t("M2-nested-tag-sites", function () { function f(s) { f.last = s; return function (s2) { return s2 === f.last; }; } return (f`x`)`x`; });
t("M2b-unparenthesised", function () { function f(s) { f.last = s; return function (s2) { return s2 === f.last; }; } return f`x``x`; });
// M3 shorthand forms (the bridge shares one node for key and value)
t("M3-shorthand", function () { var a = 1, b = 2; var o = { a, b }; var { a: x, b: y = 5 } = o; var p, q; ({ p, q = 3 } = o); return [o.a, o.b, x, y, p, q].join("|"); });
// M4 default parameter and elision patterns (library nodes with no bridged counterpart and the reverse)
t("M4-defaults-elisions", function () { function g(a, b = a + 1, [, c] = [0, 9]) { return a + b + c; } var [, , z] = [1, 2, 3]; return g(1) + "|" + z; });
