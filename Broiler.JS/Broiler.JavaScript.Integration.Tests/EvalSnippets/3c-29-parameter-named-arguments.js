function f(arguments = 1, g = () => arguments) { var arguments; var s = arguments; arguments = 2; return [s, g(), arguments].join(); }
print("3c-29-parameter-named-arguments => " + f());
/* =>
3c-29-parameter-named-arguments => 1,1,2
*/
