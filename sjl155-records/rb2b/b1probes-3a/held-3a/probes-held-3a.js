// SJL-15.5 B-1 redo: B-1 probes drafted by commit 3a's design (RB-2b, 2026-12-11, paper) and HELD by its fixer [S]: not
// proposed for the set hashed before RB-4 (manifest-held-3a.tsv gives each reason). Written from the merged words of rows
// RS2, FF5 and K14's entry (answer 95a): no window-1 name or text. Expected answers: node v22's.
tt("rs2-arrow-block-arguments-enclosing", "__reached = true; function f() { var g = () => { { function arguments() {} } return typeof arguments; }; var r = g(); return r + '|' + typeof arguments; } f(1)");
tt("rs2-arrow-block-arguments-program", "__reached = true; var r = (() => { { function arguments() {} } return typeof arguments; })(); r + '|' + typeof globalThis.arguments");
tt("rs2-arrow-eval-shadowed-var", "__reached = true; function f() { var x = 1; var g = () => { eval('var x = 2'); return x; }; return g() + ':' + x; } f()");
tt("rs2-arrow-eval-closure", "__reached = true; function f() { var g = () => { eval('var y = 3'); return () => y; }; var k = g(); return k() + ':' + typeof y; } f()");
tt("rs2-for-let-direct-eval", "__reached = true; var r = []; for (let i = 0; i < 3; i++) { r.push(() => eval('i')); } r.map(function (g) { return g(); }).join()");
