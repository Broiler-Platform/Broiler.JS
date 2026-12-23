const f = (p = eval("var arguments = 'param'"), q = () => arguments) => arguments;
print("3a-21-arrow-param-eval => " + f() + "|" + typeof arguments);
/* =>
3a-21-arrow-param-eval => param|undefined
*/
