// FF4 proxy sites (FastCompiler L732/L839): an arrow with a non-simple list and no parameter expression holding a block
// function named arguments. The proxy (!HasSimpleParameterList) and the model's separate environment differ here.
function outer() {
  var g = ({ a }) => { { function arguments() { return 'fn'; } } return typeof arguments + '|' + arguments(); };
  return g({ a: 1 });
}
print(outer(5));
