// FF1, dynamic functions: a Function constructor body with its own directive is strict; one without is sloppy.
var s = new Function("'use strict'; return this === undefined;");
var l = new Function("return this === undefined;");
var r; try { new Function('a = 1', "'use strict'; return a;"); r = 'none'; } catch (e) { r = e.name; }
print(s() + ',' + l() + ',' + r);
