var r = (0, eval)("var f1 = function () {}; var g1 = () => 1; var h1 = async function () {}; var i1 = function* () {}; [f1.name, g1.name, h1.name, i1.name].join()");
print("3f-01-indirect-var-kinds => " + r);
/* =>
3f-01-indirect-var-kinds => f1,g1,h1,i1
*/
