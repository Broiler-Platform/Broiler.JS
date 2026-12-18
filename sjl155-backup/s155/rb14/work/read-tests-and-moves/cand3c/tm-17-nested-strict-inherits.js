// FF1: a nested function, an arrow and a method inherit a directive's strictness; a sibling outside does not.
function f() { 'use strict'; return [function () { return this; }(), (() => this)(), ({ m() { return (function () { return this; })(); } }).m()].map(String).join(); }
function g() { return (function () { return typeof this; })(); }
print(f() + '|' + g());
