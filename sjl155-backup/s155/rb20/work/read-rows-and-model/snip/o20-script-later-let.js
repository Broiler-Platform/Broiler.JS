// [S] Script: a later let in an enclosing block (model: no Script alias); typeof before/after
var r0 = typeof h;
{ { function h() {} } let h; }
var r1; try { h; r1 = "bound"; } catch (e) { r1 = e.constructor.name; }
print("o20 " + r0 + ":" + r1);
