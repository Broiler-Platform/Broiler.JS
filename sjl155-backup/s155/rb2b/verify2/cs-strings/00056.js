function f(a) {
    var first = f.arguments;
    var second = f.arguments;
    return [first.length === second.length, first[0] === second[0], first[0]].join(',');
}
f(42);