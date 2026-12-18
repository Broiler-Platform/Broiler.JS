var during;
function F(a) { during = [F.arguments === null, F.arguments.length, F.arguments[0]].join(','); }
new F(5);
during + '|' + (F.arguments === null);