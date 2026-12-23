function g() { var h = (a = 1) => { var arguments; { function arguments() {} } return typeof arguments; };
  return h() + "|" + typeof arguments; }
print("3e-25-nonsimple-arrow-var-arguments-block-fn => " + g());
/* =>
3e-25-nonsimple-arrow-var-arguments-block-fn => function|object
*/
