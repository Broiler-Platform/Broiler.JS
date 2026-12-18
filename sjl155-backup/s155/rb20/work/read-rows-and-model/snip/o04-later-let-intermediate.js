// [S] K1 'a later lexical declaration' in an intermediate block (model: not admitted)
function t() { { { function g() {} } let g = 1; } try { g; return "bound:" + typeof g; } catch (e) { return e.constructor.name; } }
print("o04 " + t());
