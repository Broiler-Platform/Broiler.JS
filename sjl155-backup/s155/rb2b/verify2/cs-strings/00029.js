var callThis;
var evalThis;

function capture() {
  eval('evalThis = this');
  callThis = this;
}

function thrownCtor(fn) {
  try {
    fn();
    return 'no-throw';
  } catch (e) {
    return e.constructor.name;
  }
}

capture.call(true);

[
  callThis === evalThis,
  thrownCtor(function () { Function('"use strict"; 010'); })
].join('|');