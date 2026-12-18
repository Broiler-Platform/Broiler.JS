// review check: a parameter named arguments in a function with parameter expressions and a body var of that name
function f(arguments = 1, g = () => arguments) { var arguments; var s = arguments; arguments = 2; return [s, g(), arguments].join(','); }
function h(a = 1, g = () => a) { { function a() {} } return [typeof a, g()].join(','); }
console.log(f() + '|' + h());
