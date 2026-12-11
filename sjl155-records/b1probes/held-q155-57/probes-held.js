// SJL-15.5 B-1 redo: B-1 probes HELD for owner question Q-155-57 (drafted 2026-12-11, not asked, not decided).
// Not in the run set. Each records the edition's answer where node 22 departs from it; added to probes/ before
// the set is hashed only if Q-155-57 is answered so.
// [S] 2026-12-11, RB-2c: Q-155-57 answered 100a ("Add the pinned one"): de3-param-initialiser-var-arguments
// moved to probes/; these five stay out (K14's arrow read before its block function unchecked at step d).
tt("de3-catch-destructured-in-function", "__reached = true; function f() { try { throw [1]; } catch ([x]) { try { eval('var x = 3;'); } catch (e) { return e.name; } return x; } } f()");
tt("ff6-static-block-arguments", "__reached = true; var r; class C { static { try { r = eval('if (0) arguments; \"ok\"'); } catch (e) { r = e.name; } } } r");
tt("pn1-heritage-own-name", "__reached = true; var r; try { class C extends (eval('if (0) #p in {}; Object')) { #p; } r = 'ok'; } catch (e) { r = e.name; } r");
tt("blockargs-arrow-non-simple", "__reached = true; function outer() { var g = (a = 1) => { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; }; return g(); } outer()");
tt("blockargs-arrow-simple", "__reached = true; function outer() { var g = (a) => { var before = typeof arguments; { function arguments() {} } return before + '|' + typeof arguments; }; return g(1); } outer()");
