function f() { var x = 0; return (() => { eval("var x = 1"); with ({}) { return x; } })() + "|" + x; }
print("3a-47-arrow-eval-var-with => " + f());
/* =>
3a-47-arrow-eval-var-with => 1|0
*/
