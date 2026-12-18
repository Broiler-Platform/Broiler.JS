[
  eval(`var descriptor = Object.getOwnPropertyDescriptor(globalThis, "f");
    var summary = [
      typeof descriptor.value,
      descriptor.writable,
      descriptor.enumerable,
      descriptor.configurable
    ].join("|");
    function f() { return 234; }
    summary;`),
  (0, eval)(`var descriptor = Object.getOwnPropertyDescriptor(globalThis, "g");
    var summary = [
      typeof descriptor.value,
      descriptor.writable,
      descriptor.enumerable,
      descriptor.configurable
    ].join("|");
    if (true) function g() { return 1; }
    summary;`)
].join("||")