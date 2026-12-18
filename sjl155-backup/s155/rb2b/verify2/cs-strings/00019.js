var getCalled = false;
var setCalled = false;
Object.defineProperty(this, 'acc', {
  get: function () { getCalled = true; return 1; },
  set: function () { setCalled = true; },
  configurable: true,
  enumerable: false
});

eval("function acc() { return 'ok'; }");

var descriptor = Object.getOwnPropertyDescriptor(this, 'acc');
[
  getCalled,
  setCalled,
  typeof descriptor.value,
  descriptor.writable,
  descriptor.enumerable,
  descriptor.configurable
].join('|');