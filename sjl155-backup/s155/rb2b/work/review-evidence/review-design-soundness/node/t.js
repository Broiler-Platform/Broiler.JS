const cases = {
 holderEvalRef: 'function f(){ var g = () => { var b = typeof arguments; eval(""); { function arguments(){} } return b + "|" + typeof arguments; }; return g(); } f()',
 arrowNonSimpleParamClosure: 'function f(){ var g = (a = () => typeof arguments) => { { function arguments(){} } return a() + "|" + typeof arguments; }; return g(); } f()',
 arrowParamNamedArguments: 'function f(){ var g = (arguments) => { { function arguments(){} } return eval("typeof arguments"); }; return g(5); } f()',
 arrowEvalArgsRead: 'function f(){ var g = () => { eval("var arguments = 1"); return typeof arguments; }; return g() + ":" + typeof arguments; } f(1)',
};
for (const [k, src] of Object.entries(cases)) { let r; try { r = (0, eval)(src); } catch (e) { r = 'THROW ' + e.name; } console.log(k, '=>', r); }
