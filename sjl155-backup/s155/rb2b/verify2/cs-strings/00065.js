function f(a) {
    var args = f.arguments;
    a = 'reassigned';
    var d = Object.getOwnPropertyDescriptor(args, 'length');
    return [args[0], d.writable === false, d.enumerable, d.configurable].join(',');
}
f('original');