// SJL-15.5 B-1 redo, commit 3b snippet c3b3-05-alias-read-in-function [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// The alias read from a sloppy function, a strict function and an arrow after the direct eval (no strictness gate).
{ function f() { return 1; } }
eval('{ function f() { return 2; } }');
function s() { return f(); }
function t() { 'use strict'; return f(); }
var a = () => typeof f + f();
print("c3b3-05-alias-read-in-function => " + (s() + ':' + t() + ':' + a()));
