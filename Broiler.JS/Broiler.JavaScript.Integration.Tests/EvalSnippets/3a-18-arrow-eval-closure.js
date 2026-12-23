function f() { var g = () => { eval("var y = 3"); return () => y; }; var k = g(); var a; try { a = k(); } catch (e) { a = e.name; } return a + ":" + typeof y; }
print("3a-18-arrow-eval-closure => " + f());
/* =>
3a-18-arrow-eval-closure => 3:undefined
*/
