// [S] labelled block function (model admits)
function t() { { l: function g() {} } try { g; return "bound:" + typeof g; } catch (e) { return e.constructor.name; } }
print("o19 " + t());
