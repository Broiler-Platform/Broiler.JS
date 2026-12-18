// [S] B.3.4/B.3.5: destructured catch param blocks; simple does not
function t1() { try { throw [1]; } catch ([g]) { { function g() {} } } try { g; return "bound:" + typeof g; } catch (e) { return e.constructor.name; } }
function t2() { try { throw 1; } catch (g) { { function g() {} } } try { g; return "bound:" + typeof g; } catch (e) { return e.constructor.name; } }
print("o05 " + t1() + " " + t2());
