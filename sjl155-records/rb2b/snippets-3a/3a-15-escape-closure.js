// SJL-15.5 B-1 redo, commit 3a snippet 3a-15-escape-closure [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// RS2 escape (77a: c3a3-10/11, predates patch 03), re-derived [S]: a closure that outlives the holder's frame.
function f() { var mk = () => { { function arguments() {} } return () => eval("typeof arguments"); }; var k = mk(); return k(); }
print("3a-15-escape-closure => " + f());
