function f(a = 0, g = () => arguments) { var arguments; return typeof arguments + "," + (g() === arguments); }
print("3c-18-var-arguments-separate-control => " + f());
/* =>
3c-18-var-arguments-separate-control => object,true
*/
