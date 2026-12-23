var r = [];
function f() { try { throw 1; } catch (e) { var e = 2; r.push(e); } return typeof e; }
r.push(f());
try { throw { m: 3 }; } catch ({ m }) { r.push(m); }
var e = "outer"; try { throw "in"; } catch (e) { r.push(e); } r.push(e);
try { throw 4; } catch (q) { (function () { r.push(q); })(); }
print("3d-12-catch-scopes => " + r.join(","));
/* =>
3d-12-catch-scopes => 2,undefined,3,in,outer,4
*/
