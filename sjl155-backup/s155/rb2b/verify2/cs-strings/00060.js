function f() { throw new Error('boom'); }
var threw = false;
try { f(); } catch (e) { threw = true; }
[threw, f.arguments === null, f.caller === null].join('|');