var x = "outer";
function f(a = () => x) { var x = "inner"; return a() + "," + x; }
print("3c-16-body-var-not-parameter-control => " + f());
/* =>
3c-16-body-var-not-parameter-control => outer,inner
*/
