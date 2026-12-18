function f() { return [f.arguments === null, f.caller === null].join(','); }
Object.defineProperty(f, 'arguments', { value: null });
Object.defineProperty(f, 'caller', { value: null });
var during = f(1, 2);
[during, f.arguments === null, f.caller === null].join('|');