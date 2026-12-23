function f() { return (() => { eval("var arguments = 1"); var h = () => { var r = typeof arguments; { function arguments() {} } return r; }; return h() + "|" + typeof arguments; })(); }
print("3a-43-arrow-eval-reads-past-holder => " + f(9));
/* =>
3a-43-arrow-eval-reads-past-holder => number|number
*/
