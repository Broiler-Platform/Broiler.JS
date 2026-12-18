// [S] o21 variant: which function var g holds between the inner block and the outer declaration
function t() { var seen; var peek = () => g; { { function g() { return 1; } } seen = (typeof peek() === "function") ? peek()() : typeof peek(); function g() { return 2; } } return seen + ":" + g() + ":" + peek()(); }
print("o21b " + t());
