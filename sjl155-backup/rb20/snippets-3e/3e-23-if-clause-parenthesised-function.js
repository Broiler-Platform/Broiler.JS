// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): AB1 (IsIfClauseFunction), R-3e-7. A parenthesised function expression as an if clause is no declaration.
var r; try { if (true) (function f6() {}); r = typeof f6; } catch (e) { r = e.name; }
print("3e-23-if-clause-parenthesised-function => " + r);
