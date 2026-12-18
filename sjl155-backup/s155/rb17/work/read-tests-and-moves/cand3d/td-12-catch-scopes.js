// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// SC: the catch parameter scope; B.3.5 var of the parameter name; a pattern parameter
var r = [];
function f() { try { throw 1; } catch (e) { var e = 2; r.push(e); } return typeof e; }
r.push(f());
try { throw { m: 3 }; } catch ({ m }) { r.push(m); }
var e = "outer"; try { throw "in"; } catch (e) { r.push(e); } r.push(e);
try { throw 4; } catch (q) { (function () { r.push(q); })(); }
print("td-12-catch-scopes => " + r.join(","));
