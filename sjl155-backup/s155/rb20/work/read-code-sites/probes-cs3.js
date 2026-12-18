// read-code-sites oracle probe 3: the shape of snippet 3b-17, run as a sloppy Script by node's vm module.
var vm = require("vm");
var src = "{ { function f() { return 1; } } let f; }\n" +
  "eval('{ function f() { return 2; } }');\n" +
  "r = (typeof f + ':' + f());";
var ctx = vm.createContext({});
vm.runInContext(src, ctx);
console.log("p3b17 " + ctx.r);
