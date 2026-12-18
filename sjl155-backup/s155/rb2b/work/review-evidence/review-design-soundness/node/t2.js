const cases = {
 arrowEvalVarTailToNested: 'function f(){ var g = () => { eval("var x = 2"); var h = () => eval("x"); return h(); }; return g(); } f()',
 nestedArrowInParamInit: 'function f(p = () => { eval("var x = 1"); return x; }) { return p() + ":" + typeof x; } f()',
 programArrowWriteBefore: '(() => { arguments = 5; { function arguments(){} } return typeof arguments; })() + "|" + typeof globalThis.arguments',
};
for (const [k, src] of Object.entries(cases)) { let r; try { r = (0, eval)(src); } catch (e) { r = 'THROW ' + e.name; } console.log(k, '=>', r); }
