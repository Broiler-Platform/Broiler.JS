function f(p = () => { eval("var x = 1"); return x; }) { return p() + ":" + typeof x; }
print("3a-35-param-arrow-body-eval => " + f());
/* =>
3a-35-param-arrow-body-eval => 1:undefined
*/
