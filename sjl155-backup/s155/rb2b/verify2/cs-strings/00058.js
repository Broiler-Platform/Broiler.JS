function f(a) {
    var d = Object.getOwnPropertyDescriptor(f, 'arguments');
    return [d.value === null, d.value.length, d.value[0], d.writable, d.configurable].join(',');
}
f('x');