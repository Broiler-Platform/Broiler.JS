(function () {
  function thrownCtor(source) {
    try {
      eval(source);
      return 'no-throw';
    } catch (e) {
      return e.constructor.name;
    }
  }

  return [
    thrownCtor("class C { static ['prototype']() {} }"),
    thrownCtor("class C { static get ['prototype']() { return 1; } }"),
    thrownCtor("class C { static set ['prototype'](value) {} }"),
    thrownCtor("class C { static *['prototype']() {} }")
  ].join('|');
})();