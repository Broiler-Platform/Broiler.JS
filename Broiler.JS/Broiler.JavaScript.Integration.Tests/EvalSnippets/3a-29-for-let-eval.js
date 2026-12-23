var r = []; for (let i = 0; i < 3; i++) { r.push(() => eval("i")); }
print("3a-29-for-let-eval => " + r.map(function (g) { return g(); }).join());
/* =>
3a-29-for-let-eval => 0,1,2
*/
