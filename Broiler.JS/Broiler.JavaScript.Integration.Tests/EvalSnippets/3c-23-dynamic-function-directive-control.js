var r1 = new Function("'use strict'; return this === undefined;")();
var r2 = new Function("return this === undefined;")();
var r3; try { new Function("a = 1", "'use strict';"); r3 = "ok"; } catch (e) { r3 = e.name; }
print("3c-23-dynamic-function-directive-control => " + r1 + "," + r2 + "," + r3);
/* =>
3c-23-dynamic-function-directive-control => true,false,SyntaxError
*/
