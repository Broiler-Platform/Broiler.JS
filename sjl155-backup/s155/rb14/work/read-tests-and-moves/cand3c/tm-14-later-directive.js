// FF1: a Use Strict Directive after another directive of the prologue still makes the function strict.
function f() { 'a'; "b"; 'use strict'; return this === undefined; }
print(String(f()));
