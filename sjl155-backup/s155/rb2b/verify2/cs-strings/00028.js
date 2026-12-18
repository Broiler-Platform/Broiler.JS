(function () {
  function parsesSuccessfully(code) {
    try {
      Function(code);
      return true;
    } catch (_error) {
      return false;
    }
  }

  function parseRaisesException(exception) {
    return function (code) {
      try {
        Function(code);
        return false;
      } catch (actual) {
        return exception.prototype.isPrototypeOf(actual);
      }
    };
  }

  function testLenientAndStrict(code, lenient_pred, strict_pred) {
    return strict_pred("'use strict'; " + code) && lenient_pred(code);
  }

  return [
    testLenientAndStrict('arguments=1', parsesSuccessfully, parseRaisesException(SyntaxError)),
    testLenientAndStrict('eval=1', parsesSuccessfully, parseRaisesException(SyntaxError)),
    testLenientAndStrict('(arguments)=1', parsesSuccessfully, parseRaisesException(SyntaxError)),
    testLenientAndStrict('(eval)=1', parsesSuccessfully, parseRaisesException(SyntaxError))
  ].join('|');
})();