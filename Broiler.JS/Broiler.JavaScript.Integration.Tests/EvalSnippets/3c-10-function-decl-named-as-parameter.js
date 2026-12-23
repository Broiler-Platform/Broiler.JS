function f(a, b = () => a) { function a() {} return typeof a + "," + typeof b(); }
print("3c-10-function-decl-named-as-parameter => " + f(1));
/* =>
3c-10-function-decl-named-as-parameter => function,number
*/
