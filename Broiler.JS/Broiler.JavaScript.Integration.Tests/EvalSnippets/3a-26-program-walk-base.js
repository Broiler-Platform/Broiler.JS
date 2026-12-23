function f() { eval("var q = 1"); var r = (0, eval)("typeof q"); return r; }
print("3a-26-program-walk-base => " + f());
/* =>
3a-26-program-walk-base => undefined
*/
