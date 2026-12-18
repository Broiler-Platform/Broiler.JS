eval('{ function directGlobal() { return "direct declaration"; } }');
var direct = typeof directGlobal + "|" + directGlobal();
var functionLocal = (function () {
  eval('{ function local() { return "local declaration"; } }');
  return typeof local + "|" + local();
  var local = 123;
}());
(0, eval)('{ function indirectGlobal() { return "indirect declaration"; } }');
var indirect = typeof indirectGlobal + "|" + indirectGlobal();
var directGlobal = 123;
var indirectGlobal = 123;
direct + "||" + functionLocal + "||" + indirect