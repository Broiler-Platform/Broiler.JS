// [S] switch CaseBlock block function
function t(x) { switch (x) { case 1: function g() {} } try { g; return "bound:" + typeof g; } catch (e) { return e.constructor.name; } }
print("o06 " + t(1) + " " + t(2));
