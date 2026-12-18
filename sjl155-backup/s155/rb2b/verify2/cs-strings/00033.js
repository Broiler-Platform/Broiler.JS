[
  (function() {
    var after;
    eval('{ function f() { return "inner declaration"; } }after = f; function f() { return "outer declaration"; }');
    return typeof after + "|" + after();
  }()),
  (function() {
    var f = 88;
    var initial;
    eval('initial = f; function f() { return 33; }');
    return typeof initial + "|" + initial();
  }())
].join("||")