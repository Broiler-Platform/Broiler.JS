// SJL-15.5 B-1 redo, commit 3a snippet 3a-25-program-walk [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// Program-scope walk (77a: c3a3-13, predates patch 03), re-derived [S]: an indirect eval run while a holder's frame is live.
function f() { var g = () => { { function arguments() {} } var r = (0, eval)("typeof arguments"); return r; }; return g(); }
print("3a-25-program-walk => " + f());
