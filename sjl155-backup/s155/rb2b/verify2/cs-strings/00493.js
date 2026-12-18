
(function() {
  var log = [];
  log.push(arguments.toString());
  {
    log.push(typeof arguments);
    log.push('' + arguments());
    function arguments() {}
    log.push('' + arguments());
  }
  log.push(typeof arguments);
  return log.join('|');
}());