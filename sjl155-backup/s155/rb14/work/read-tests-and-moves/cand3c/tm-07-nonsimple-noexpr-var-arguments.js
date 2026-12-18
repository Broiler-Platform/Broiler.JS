// FF4 proxy site VisitBlock L98: a non-simple list with no parameter expression and a body var arguments (one
// environment by the model; the proxy seeds a separate binding). Expected unobservable.
function f([a], ...rest) { var before = typeof arguments; var arguments; var same = typeof arguments; arguments = 9; return before + '|' + same + '|' + arguments + '|' + a + rest.length; }
print(f([1], 2, 3));
