// [S] FF3: eval inside an arrow nested in f reads f's arguments (ArgumentsNeeded of f true; f's DirectEvalInBody false)
function f(a) { return (() => eval("arguments[0]"))(); }
print("o17 " + f(4));
