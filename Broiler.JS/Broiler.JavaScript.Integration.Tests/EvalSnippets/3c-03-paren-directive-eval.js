function f() {
  var r = eval("'use strict'; var v3c03 = 1; typeof v3c03");
  eval("('use strict'); var w3c03 = 2;");
  return r + ":" + typeof v3c03 + ":" + typeof w3c03;
}
print("3c-03-paren-directive-eval => " + f());
/* =>
3c-03-paren-directive-eval => number:undefined:number
*/
