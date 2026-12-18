// RB-17 reader (tests-and-moves) candidate for commit 3d, a DRAFT (not a step input; paper only, 2026-12-16).
// DE2: functions are initialised before the body runs, in a nested block too (block entry)
function f() { var r = [typeof a, typeof b]; function a() {} { r.push(typeof c); function c() {} } var b = 1; return r.join(""); }
print("td-21-hoisting-order-in-body => " + f());
