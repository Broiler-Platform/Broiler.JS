function f(a) {
    return [
        Object.keys(f).join(','),
        Object.getOwnPropertyNames(f).indexOf('arguments') >= 0,
        JSON.stringify(f) === undefined
    ].join('|');
}
f(1);