// Issue914ArgumentsParamVarEnvTests' sources (R3 f711a2b0, Integration.Tests), each evaluated as its own Script by indirect eval.
var src = [
  "function g8(h=()=>arguments){ var arguments=0; return arguments; } g8()",
  "function g8(h=()=>arguments){ var arguments=0; return (arguments===h()); } g8()",
  "function g9(h=()=>arguments){ var arguments; return (void 0===arguments); } g9()",
  "function g9(h=()=>arguments){ var arguments; return (h()===arguments); } g9()",
  "function g9(h=()=>arguments){ var arguments; arguments=0; return (arguments===h()); } g9()",
  "function g(h=()=>arguments){ return (arguments===h()); } g()",
  "function g(){ var arguments = 5; return arguments; } g(1,2,3)",
  "function g(){ return arguments.length; } g(1,2,3)",
  "function g(h=()=>arguments){ var arguments=0; return Object.prototype.toString.call(h()); } g()"];
print(src.map(function (s) { return String((0, eval)(s)); }).join('|'));
