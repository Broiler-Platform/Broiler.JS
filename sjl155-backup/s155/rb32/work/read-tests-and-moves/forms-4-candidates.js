// RB-32 reader (tests-and-moves): CANDIDATE expression-family forms for commit 4, drafted only as evidence for an
// owner question (a new step input is the owner's, 89a/94a). Run under node as a Script; each line prints "<id> => <answer>".
var log;
function t(id, fn) { try { print(id + " => " + fn()); } catch (e) { print(id + " => THROWS " + e.name); } }
t("4c-01-optional-call-this", function () { var o = { v: 7, m() { return this && this.v; } }; return o?.m() + "|" + (o.m)?.() + "|" + o?.["m"]?.(); });
t("4c-02-optional-short-circuit-key", function () { var n = 0; var o = null; o?.[n++]; o?.a.b[n++]; return n; });
t("4c-03-nullish-coalesce-order", function () { log = []; var a = () => (log.push("a"), null), b = () => (log.push("b"), 0); var r = a() ?? b(); return r + "|" + log.join(","); });
t("4c-04-logical-assign-member-order", function () { log = []; var o = { get p() { log.push("get"); return 0; }, set p(v) { log.push("set" + v); } }; o.p ||= 5; o.p &&= 6; o.p ??= 7; return log.join(","); });
t("4c-05-compound-member-order", function () { log = []; var o = { get x() { log.push("g"); return 1; }, set x(v) { log.push("s" + v); } }; var k = () => (log.push("k"), "x"); o[k()] += (log.push("r"), 2); return log.join(","); });
t("4c-06-update-member-order", function () { log = []; var o = { get x() { log.push("g"); return "1"; }, set x(v) { log.push("s" + typeof v + v); } }; var r = o.x++; return typeof r + r + "|" + log.join(","); });
t("4c-07-tagged-template-identity", function () { function tag(s) { return s; } function f() { return tag`a${1}b`; } return (f() === f()) + "|" + Object.isFrozen(f()) + "|" + f().raw.join("/"); });
t("4c-08-template-tostring-order", function () { log = []; var a = { toString() { log.push("a"); return "A"; } }, b = { toString() { log.push("b"); return "B"; } }; return `${a}-${b}` + "|" + log.join(","); });
t("4c-09-spread-call-new", function () { function F(...a) { this.n = a.length; } var xs = [1, 2]; return Math.max(...xs, 0, ...[3]) + "|" + new F(...xs, ...[9]).n; });
t("4c-10-delete-forms", function () { var o = { a: 1 }; var r1 = delete o.a; var r2 = delete o["b"]; var r3 = delete 1; return r1 + "," + r2 + "," + r3 + "," + ("a" in o); });
t("4c-11-typeof-undeclared-and-tdz", function () { var r = typeof notDeclaredAnywhere4c; try { typeof tdz4c; } catch (e) { r += "|" + e.name; } let tdz4c = 1; return r; });
t("4c-12-comma-and-conditional", function () { var i = 0; var r = (i++, i++, i) ? (i += 10, i) : -1; return r; });
t("4c-13-exponent-assoc-unary", function () { return 2 ** 3 ** 2 + "|" + (-2) ** 2 + "|" + 2 ** -1; });
t("4c-14-super-property-in-object-method", function () { var p = { m() { return "p" + this.k; } }; var o = { __proto__: p, k: 1, m() { return "o" + super.m(); } }; return o.m(); });
t("4c-15-new-target-in-arrow", function () { function F() { return (() => new.target === F)(); } var r = new F(); return typeof r + "|" + F(); });
t("4c-16-call-member-this-paren", function () { var o = { f() { return this === o; } }; return o.f() + "," + (o.f)() + "," + (0, o.f)() ; });
t("4c-17-in-instanceof-private", function () { class C { #p = 1; static has(o) { return #p in o; } } return C.has(new C()) + "," + C.has({}) + "," + ([] instanceof Array) + "," + ("length" in []); });
t("4c-18-nullish-message", function () { var cfg = {}; try { cfg.server.tls; } catch (e) { return e.name; } });
