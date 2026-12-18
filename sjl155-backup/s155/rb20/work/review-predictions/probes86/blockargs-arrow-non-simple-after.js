__reached = true; function outer() { var g = (a = 1) => { { function arguments() { return 'fn'; } } return typeof arguments + '|' + arguments(); }; return g(); } outer()
