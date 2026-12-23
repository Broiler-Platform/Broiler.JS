function g(a) { var h = () => { var r = typeof arguments; var arguments; { function arguments() {} } return r + "|" + typeof arguments; };
  return h() + "|" + typeof arguments + "|" + a; }
print("3e-24-arrow-var-arguments-block-fn => " + g(1));
/* =>
3e-24-arrow-var-arguments-block-fn => undefined|function|object|1
*/
