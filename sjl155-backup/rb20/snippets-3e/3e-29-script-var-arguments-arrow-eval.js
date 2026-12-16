// SJL-15.5 B-1 redo, commit 3e (stage RB-20, paper): a DRAFT snippet of design-3e.md section 7, not a step input.
// Row(s): FF3 (R-3a-5; the ArgumentsChain program-root guard), CI-12. A Script var arguments and a program-level arrow whose direct eval declares and assigns arguments.
var arguments = "top";
var h = () => { eval("var arguments = 'e'"); return arguments; };
var k = () => { eval("arguments = 'set'"); return arguments; };
var r1; try { r1 = h(); } catch (e) { r1 = e.name; }
var r2 = arguments;
var r3; try { r3 = k(); } catch (e) { r3 = e.name; }
print("3e-29-script-var-arguments-arrow-eval => " + r1 + "|" + r2 + "|" + r3 + "|" + arguments);
