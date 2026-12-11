// SJL-15.5 B-1 redo, commit 3b snippet 3b-11-global-read-in-eval-function [S], written 2026-12-11 at RB-2c (paper), after the lost runs were seen.
// M8 control: a Global answer read in a function whose eval declares the name has no compile-time outer binding; the
// run-time lookup finds the eval's binding.
function g() { eval('var y = 2'); return typeof Math + ':' + y; }
print("3b-11-global-read-in-eval-function => " + (g()));
