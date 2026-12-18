// [S] FF3/FF5: eval in a catch parameter's or an arrow parameter's pattern default (the AST detector's misses, VisitCallExpression L155-156)
function f() { try { throw {}; } catch ({ a = eval("arguments.length") }) { return a; } }
function g() { return (({ a = eval("arguments.length") }) => a)({}); }
print("o25 " + f(1, 2) + " " + g(1, 2, 3));
