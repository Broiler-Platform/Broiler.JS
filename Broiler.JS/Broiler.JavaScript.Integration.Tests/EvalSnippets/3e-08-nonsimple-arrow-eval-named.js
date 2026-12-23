function outer() { var g = (a = 1) => { { function eval() { return "fe"; } } var t; try { t = typeof eval + "|" + eval(); } catch (e) { t = e.name; } return t; }; return g(); }
function outer2() { var g = (a = 1) => { var t = typeof arguments; { function arguments() { return "fa"; } } return t + "|" + typeof arguments; }; return g(); }
print("3e-08-nonsimple-arrow-eval-named => " + outer() + ":" + outer2(5));
/* =>
3e-08-nonsimple-arrow-eval-named => function|fe:object|function
*/
