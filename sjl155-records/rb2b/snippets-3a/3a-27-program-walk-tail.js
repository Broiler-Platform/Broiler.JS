// SJL-15.5 B-1 redo, commit 3a snippet 3a-27-program-walk-tail [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Program-scope walk (77a: c3a3-12, made by patch 03), re-derived [S]: the indirect eval in tail position of a held holder.
function f() { var g = () => { { function arguments() {} } if (0) eval(""); return (0, eval)("typeof arguments"); }; return g(); }
print("3a-27-program-walk-tail => " + f());
