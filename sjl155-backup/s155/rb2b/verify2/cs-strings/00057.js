function f() {}
var d = Object.getOwnPropertyDescriptor(f, 'arguments');
var c = Object.getOwnPropertyDescriptor(f, 'caller');
[
    typeof d, 'value' in d, 'get' in d, d.writable, d.enumerable, d.configurable, d.value === null,
    typeof c, 'value' in c, 'get' in c, c.writable, c.enumerable, c.configurable, c.value === null
].join('|');