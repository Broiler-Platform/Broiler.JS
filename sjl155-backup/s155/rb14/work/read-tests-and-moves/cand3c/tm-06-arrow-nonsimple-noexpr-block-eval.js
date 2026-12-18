// FF4 proxy sites: the same with a block function named eval.
function outer() {
  var g = ([a]) => { { function eval() { return 'fn'; } } return typeof eval + '|' + eval(); };
  return g([1]);
}
print(outer());
