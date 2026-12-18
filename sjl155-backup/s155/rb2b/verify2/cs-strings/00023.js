(function () {
  var args = (function () { return arguments; }());
  var defaultTag = Object.prototype.toString.call(args);
  Object.defineProperty(args, Symbol.toStringTag, { value: 'test262' });
  var overriddenTag = Object.prototype.toString.call(args);
  return defaultTag + '|' + overriddenTag;
})()