var seen = [];
function f(n) {
    seen.push('enter' + n + ':' + f.arguments[0]);
    if (n > 0) f(n - 1);
    seen.push('exit' + n + ':' + f.arguments[0]);
}
f(2);
seen.join(',') + '|' + (f.arguments === null);