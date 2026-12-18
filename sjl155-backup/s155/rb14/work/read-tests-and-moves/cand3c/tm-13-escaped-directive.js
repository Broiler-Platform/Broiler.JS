// FF1: a directive whose raw text is "use strict" with an escape is not a Use Strict Directive.
function f() { 'use\x20strict'; return this === undefined; }
function g() { 'use strict'; return this === undefined; }
print(f() + ',' + g());
