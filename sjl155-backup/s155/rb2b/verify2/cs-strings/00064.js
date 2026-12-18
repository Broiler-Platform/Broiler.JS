function f() {}
function threw(fn) { try { fn(); return 'no-throw'; } catch (e) { return e.constructor.name; } }
var sloppy = (function () { f.arguments = 1; return f.arguments === null; })();
[sloppy, threw(function () { 'use strict'; f.arguments = 1; })].join('|');