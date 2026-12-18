(function () {
  var value = 1;
  var inner = eval('value = 2; typeof value + "|" + value;');
  return inner + "|" + value;
}())