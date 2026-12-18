(function () {
  var args = (function () { return arguments; }());
  return [
    Object.prototype.toString.call(Math),
    Object.prototype.toString.call(JSON),
    Object.prototype.toString.call(args)
  ].join('|');
})()