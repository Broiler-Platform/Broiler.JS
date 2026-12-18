
var obj = { test: function () {
  var args = obj.test.arguments;
  return (args !== null) + ',' + args[0] + ',' + args[1] + ',' + args.length;
} };
obj.test(5, undefined);