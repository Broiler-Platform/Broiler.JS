// SJL-15.5 B-1 redo, commit 3a snippet 3a-31-async-arrow-holder [S], written 2026-12-11 at RB-2b (paper), after the lost runs were seen.
// F-3a-7: an async arrow holding a block function arguments, read through its own eval.
var h = async () => { { function arguments() {} } return eval("typeof arguments"); };
h().then((v) => print("3a-31-async-arrow-holder => " + v + "|" + typeof arguments));
