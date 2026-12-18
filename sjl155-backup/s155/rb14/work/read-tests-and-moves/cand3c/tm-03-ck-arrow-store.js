// FF1, class code: an arrow in a computed key assigning to an undeclared name throws ReferenceError (strict).
var r = 'none';
try { class C { [(() => { undeclaredInKey3c = 1; return 'k'; })()]() {} } } catch (e) { r = e.name; }
print(r + ':' + typeof globalThis.undeclaredInKey3c);
