var r = (() => typeof arguments)();
var s; try { s = String(arguments); } catch (e) { s = e.name; }
print("3e-02-script-arguments => " + r + "|" + typeof arguments + "|" + s);
/* =>
3e-02-script-arguments => undefined|undefined|ReferenceError
*/
