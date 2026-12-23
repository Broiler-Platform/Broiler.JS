function a() { "use strict"; return this === undefined; }
function b() { "x"; "use strict"; return this === undefined; }
function c() { 'use\x20strict'; return this === undefined; }
var h;
class D extends (function () { h = this === undefined; return Object; })() {}
print("3c-07-directive-controls => " + a() + ":" + b() + ":" + c() + ":" + h);
/* =>
3c-07-directive-controls => true:true:false:true
*/
