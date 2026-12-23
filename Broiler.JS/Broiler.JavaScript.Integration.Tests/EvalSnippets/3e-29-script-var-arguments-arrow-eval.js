var arguments = "top";
var h = () => { eval("var arguments = 'e'"); return arguments; };
var k = () => { eval("arguments = 'set'"); return arguments; };
var r1; try { r1 = h(); } catch (e) { r1 = e.name; }
var r2 = arguments;
var r3; try { r3 = k(); } catch (e) { r3 = e.name; }
print("3e-29-script-var-arguments-arrow-eval => " + r1 + "|" + r2 + "|" + r3 + "|" + arguments);
/* =>
3e-29-script-var-arguments-arrow-eval => e|top|set|set
*/
