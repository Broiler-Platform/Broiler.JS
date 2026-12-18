var globalCount = 0;
function f(n) {
  "use strict";
  if (n === 0) { globalCount += 1; return; }
  return eval(n - 1);
}
eval = f;
f(300000);
'' + globalCount;