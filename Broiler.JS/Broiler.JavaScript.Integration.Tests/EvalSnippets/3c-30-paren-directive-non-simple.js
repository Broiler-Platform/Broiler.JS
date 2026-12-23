function f(a = 1) { ("use strict"); return this === undefined; }
print("3c-30-paren-directive-non-simple => " + f());
/* =>
3c-30-paren-directive-non-simple => false
*/
