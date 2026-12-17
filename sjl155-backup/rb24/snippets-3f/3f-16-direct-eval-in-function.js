// SJL-15.5 B-1 redo, commit 3f (stage RB-24, paper): a DRAFT snippet of design-3f.md section 7, not a step input.
// Row: NE1. Direct eval inside a sloppy function: a var new to the function and a ??= to the function's own var (design-3f 3.9 L3).
var r17a = (function () { eval('var f17 = function () {}'); return f17.name; })();
var r17b = (function () { var a17; eval('a17 ??= function () {}'); return a17.name; })();
print("3f-16-direct-eval-in-function => " + r17a + "|" + r17b);
