function f() { ("use strict"); return this === undefined; }
function g() { ("x"); "use strict"; return this === undefined; }
print("3c-01-paren-directive-functions => " + f() + ":" + g());
/* =>
3c-01-paren-directive-functions => false:false
*/
