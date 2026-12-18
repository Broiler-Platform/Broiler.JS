eval(`var descriptor = Object.getOwnPropertyDescriptor(globalThis, "f");
  var summary = [
    typeof descriptor.value,
    descriptor.writable,
    descriptor.enumerable,
    descriptor.configurable
  ].join("|");
  if (true) function f() { return 1; }
  summary;`);