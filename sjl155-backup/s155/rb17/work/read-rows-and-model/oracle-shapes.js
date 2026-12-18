// rows-and-model reader: node answers for shapes where the bridge's HoistingScope and the model's Declarations differ.
const shapes = [
  ["single-env-param-var", "(function(a){ var a; return a; })(5)"],
  ["single-env-param-fn", "(function(a){ function a(){} return typeof a; })(5)"],
  ["arrow-single-env-var", "(({ a }) => { var a; return a; })({ a: 5 })"],
  ["arrow-simple-var", "((a) => { var a; return a; })(5)"],
  ["sep-env-param-var", "(function(a, b = 1){ var a; return a; })(5)"],
  ["dup-block-fn", "(function(){ { function g(){return 1} function g(){return 2} return g(); } })()"],
  ["dup-var-fn", "(function(){ var f = 1; function f(){} return typeof f; })()"],
  ["forof-let-body-fn", "(function(){ var out=[]; for (let x of [1,2]) { out.push(h()); function h(){ return x; } } return out.join(); })()"],
  ["forin-let-closure", "(function(){ var fs=[]; for (let k in {p:1,q:2}) fs.push(()=>k); return fs.map(f=>f()).join(); })()"],
  ["cstyle-let-body-fn", "(function(){ var out=[]; for (let i=0;i<2;i++) { out.push(h()); function h(){ return i; } } return out.join(); })()"],
  ["switch-case-fn", "(function(){ switch(1){ case 1: return typeof s; function s(){} } })()"],
  ["if-clause-fn-param", "(function(f){ if (true) function f(){ return 2 } return typeof f; })(1)"],
  ["catch-destructured", "(function(){ try { throw {e:3} } catch ({e}) { var e = 4; } return typeof e; })()"],
  ["block-let-tdz", "(function(){ try { { x; let x = 1; } } catch (err) { return err.constructor.name; } })()"],
];
for (const [id, src] of shapes) {
  let out;
  try { out = String((0, eval)(src)); } catch (e) { out = "throws " + e.constructor.name; }
  console.log(id + "\t" + out);
}
