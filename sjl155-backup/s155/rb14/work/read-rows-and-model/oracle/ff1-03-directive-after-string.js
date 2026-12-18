function f() { "a"; "use strict"; return this === undefined; }
function g() { "a" + 1; "use strict"; return this === undefined; }
print(f() + "," + g());
