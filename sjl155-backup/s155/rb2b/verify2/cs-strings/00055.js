function f(a, b) {
    return [f.arguments === null, f.arguments.length, f.arguments[0], f.arguments[1]].join(',');
}
var before = f.arguments === null;
var during = f(7, 8);
var after = f.arguments === null;
[before, during, after].join('|');