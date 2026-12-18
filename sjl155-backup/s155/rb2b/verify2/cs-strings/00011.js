[
  eval('{ function f() { return "declaration"; } } typeof f + "|" + f();'),
  (function () {
    var after;
    eval('{ function g() { return "inner declaration"; } } after = g;');
    return typeof after + "|" + after();
  }()),
  (function () {
    var updated;
    eval('{ function h() { return "first declaration"; } }if (true) function h() { return "second declaration"; } else function _h() {}updated = h;');
    return typeof updated + "|" + updated();
  }())
].join("||")