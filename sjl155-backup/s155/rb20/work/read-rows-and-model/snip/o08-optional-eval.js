// [S] eval?.() is not a direct-eval candidate (model); the compiler's AST scan counts it
function f(a) { var x = 1; return eval?.("typeof x") + ":" + eval?.("typeof arguments"); }
print("o08 " + f(1));
