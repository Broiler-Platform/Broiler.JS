function getErrorName(run) {
  try {
    run();
    return "no error";
  } catch (e) {
    return e.name;
  }
}

[
  getErrorName(function () {
    async function * f(p = eval("var arguments = 'param'")) {
      function arguments() {}
    }
    f();
  }),
  getErrorName(function () {
    ({
      method(p = eval("var eval = 'param'")) {
        let eval;
      }
    }).method();
  }),
  getErrorName(function () {
    function f(p = eval("var arguments = 'param'")) {
      var arguments;
    }
    f();
  })
].join("|");