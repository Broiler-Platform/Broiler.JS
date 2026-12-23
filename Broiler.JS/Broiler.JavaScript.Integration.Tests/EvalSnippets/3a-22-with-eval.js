var o = { x: "o" }; function f() { var x = "f"; with (o) { return eval("x"); } }
print("3a-22-with-eval => " + f());
/* =>
3a-22-with-eval => o
*/
