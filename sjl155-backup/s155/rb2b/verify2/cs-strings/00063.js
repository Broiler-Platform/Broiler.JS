function f() { 'use strict'; }
function threw(fn) { try { fn(); return 'no-throw'; } catch (e) { return e.constructor.name; } }
[
    Object.getOwnPropertyDescriptor(f, 'arguments') === undefined,
    Object.getOwnPropertyDescriptor(f, 'caller') === undefined,
    threw(function () { return f.arguments; }),
    threw(function () { return f.caller; })
].join('|');