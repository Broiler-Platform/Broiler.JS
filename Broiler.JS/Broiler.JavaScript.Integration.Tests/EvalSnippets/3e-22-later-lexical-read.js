function f() { { { function g() {} } let g; } try { return String(g); } catch (e) { return e.name; } }
print("3e-22-later-lexical-read => " + f());
/* =>
3e-22-later-lexical-read => ReferenceError
*/
