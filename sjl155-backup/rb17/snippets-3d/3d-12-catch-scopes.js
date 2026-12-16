// SJL-15.5 B-1 redo, commit 3d snippet 3d-12-catch-scopes [S], written 2026-12-16 at RB-17 (paper), a DRAFT:
// not in s155/b1/inputs; a diag run or a v13 list change only by an owner answer (design-3d.md 7).
// the catch parameter scope; a B.3.5 var of the parameter name; a pattern parameter
var r = [];
function f() { try { throw 1; } catch (e) { var e = 2; r.push(e); } return typeof e; }
r.push(f());
try { throw { m: 3 }; } catch ({ m }) { r.push(m); }
var e = "outer"; try { throw "in"; } catch (e) { r.push(e); } r.push(e);
try { throw 4; } catch (q) { (function () { r.push(q); })(); }
print("3d-12-catch-scopes => " + r.join(","));
