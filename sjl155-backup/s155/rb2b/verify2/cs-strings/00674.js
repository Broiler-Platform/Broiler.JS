var globalCount = 0;
var f, scope = {};
with (scope) {
  f = function (n) {
    "use strict";
    if (n === 0) { globalCount += 1; return; }
    return eval(n - 1);
  }
}
scope.eval = f;
f(300000);
'' + globalCount;