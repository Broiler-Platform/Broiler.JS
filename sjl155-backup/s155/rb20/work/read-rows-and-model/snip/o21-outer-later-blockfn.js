// [S] an enclosing block's own block function of the name, declared after (model: inner not admitted)
function t() { var seen; var peek = () => g; { { function g() { return 1; } } seen = typeof peek(); function g() { return 2; } } return seen + ":" + g(); }
print("o21 " + t());
